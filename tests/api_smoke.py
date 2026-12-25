"""Integration test against a real, local API and PostgreSQL. Creates test records (no DELETE)."""
import argparse, concurrent.futures, datetime, json, os, urllib.request, urllib.error

parser = argparse.ArgumentParser()
parser.add_argument("--base", default="http://localhost:5000")
parser.add_argument("--state")
parser.add_argument("--verify-restart", action="store_true")
args = parser.parse_args()
base = args.base.rstrip("/")
def req(method,path,status,token=None,body=None):
    headers={"Content-Type":"application/json"}
    if token: headers["Authorization"]="Bearer "+token
    request=urllib.request.Request(base+path,data=None if body is None else json.dumps(body).encode(),headers=headers,method=method)
    try:
        with urllib.request.urlopen(request,timeout=15) as result: code,raw=result.status,result.read()
    except urllib.error.HTTPError as error: code,raw=error.code,error.read()
    value=json.loads(raw) if raw else None
    if isinstance(status,tuple): assert code in status,(method,path,status,code,value)
    else: assert code==status,(method,path,status,code,value)
    print(f"PASS {method} {path} → {code}")
    return value,code
def login(name,password):
    return req("POST","/api/auth/login",200,body={"name":name,"password":password})[0]
admin=login("Иванов Иван",os.getenv("TEST_ADMIN_PASSWORD","TeacherLab11!2026"))
coach=login("Петров Пётр",os.getenv("TEST_COACH_PASSWORD","RoomAdminLab11!2026"))
other=login("Смирнова Анна",os.getenv("TEST_COACH_PASSWORD","RoomAdminLab11!2026"))
a,c,o=admin["token"],coach["token"],other["token"]
if args.verify_restart:
    old=json.load(open(args.state,encoding="utf-8"))
    item=req("GET",f"/api/bookings/{old['id']}",200,a)[0]
    assert all(item[k]==old[k] for k in ("id","number","status","assigneeUserId","bookingDate","bookingTime"))
    print("PASS запись сохранена после рестарта:", item["id"], item["number"])
    raise SystemExit
req("GET","/health",200)
req("GET","/api/bookings",401)
day=(datetime.date.today()+datetime.timedelta(days=30)).isoformat()
existing=req("GET","/api/bookings",200,a)[0]
while any(b["bookingDate"]==day for b in existing):
    day=(datetime.date.fromisoformat(day)+datetime.timedelta(days=1)).isoformat()
payload={"title":"Проверка расписания","hallId":1,"description":"Интеграционный тест учебной системы.","bookingDate":day,"bookingTime":"10:00:00"}
req("POST","/api/bookings",401,body=payload)
req("POST","/api/bookings",403,c,payload)
req("POST","/api/bookings",400,a,{**payload,"title":"abc"})
req("POST","/api/bookings",400,a,{**payload,"hallId":999999})
req("POST","/api/bookings",400,a,{**payload,"bookingTime":"10:30:00"})
req("GET","/api/bookings/999999",404,a)
rooms=req("GET","/api/bookings/rooms",200,a)[0]
assert len(rooms)>=4
people=req("GET","/api/bookings/assignees",200,a)[0]
assert len(people)>=3
b=req("POST","/api/bookings",201,a,payload)[0]
assert b["status"]=="New" and b["assigneeUserId"] is None and b["bookingDate"]==day and b["bookingTime"][:5]=="10:00"
assert b["hallName"]
bid=b["id"]; path=f"/api/bookings/{bid}"
req("POST","/api/bookings",409,a,payload)
req("PATCH",path+"/status",409,c,{"status":"InProgress"})
req("PATCH",path+"/assignee",403,c,{"assigneeUserId":coach["id"]})
req("PATCH",path+"/assignee",400,a,{"assigneeUserId":admin["id"]})
b=req("PATCH",path+"/assignee",200,a,{"assigneeUserId":coach["id"]})[0]
assert b["status"]=="New" and b["assigneeUserId"]==coach["id"]
b2=req("POST","/api/bookings",201,a,{**payload,"hallId":2})[0]
req("PATCH",f"/api/bookings/{b2['id']}/assignee",409,a,{"assigneeUserId":coach["id"]})
req("PATCH",path+"/status",403,o,{"status":"InProgress"})
req("GET",path,403,o)
coach_items=req("GET","/api/bookings",200,c)[0]
assert all(item["assigneeUserId"]==coach["id"] for item in coach_items)
assert bid in [item["id"] for item in coach_items]
req("PATCH",path+"/status",400,c,{"status":"Done"})
req("PATCH",path+"/status",409,c,{"status":"Closed"})
b=req("PATCH",path+"/status",200,c,{"status":"InProgress"})[0]
assert b["status"]=="InProgress"
req("PATCH",path+"/assignee",409,a,{"assigneeUserId":other["id"]})
b=req("PATCH",path+"/status",200,c,{"status":"Closed"})[0]
assert b["status"]=="Closed"
req("PATCH",path+"/status",409,c,{"status":"InProgress"})
req("PATCH",f"/api/bookings/{b2['id']}/status",200,a,{"status":"Cancelled"})
req("POST","/api/bookings",201,a,{**payload,"hallId":2})
# Simultaneous POSTs: exactly one reservation wins.
with concurrent.futures.ThreadPoolExecutor(2) as pool:
    result=list(pool.map(lambda _:req("POST","/api/bookings",(201,409),a,{**payload,"hallId":3}),range(2)))
assert sorted(code for _,code in result)==[201,409]
print("PASS конкурентное бронирование (201 + 409)")
xss=req("POST","/api/bookings",201,a,{**payload,"hallId":4,"description":"<script>alert(1)</script>"})[0]
assert xss["description"]=="<script>alert(1)</script>"
if args.state:
    with open(args.state,"w",encoding="utf-8") as file: json.dump(b,file,ensure_ascii=False)
print("Все API-проверки выполнены успешно. ID:",bid,b["number"])
