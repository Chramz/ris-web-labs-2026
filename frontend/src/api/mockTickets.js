import { dateKey, shiftDate, overlaps } from '../utils/schedule.js'
const delay = () => new Promise(resolve => setTimeout(resolve, 220))
const fail = (status, message) => { throw Object.assign(new Error(message), { status }) }
const rooms = [
  { id: 1, name: 'Игровой зал №1' },
  { id: 2, name: 'Тренажёрный зал №2' },
  { id: 3, name: 'Зал групповых занятий №3' },
  { id: 4, name: 'Зал единоборств №4' },
]
const people = [
  { id: 1, name: 'Иванов Иван', role: 'Teacher' },
  { id: 2, name: 'Петров Пётр', role: 'RoomAdmin' },
  { id: 3, name: 'Смирнова Анна', role: 'RoomAdmin' },
  { id: 4, name: 'Соколов Максим', role: 'RoomAdmin' },
]
export async function mockLogin(name, password) {
  await delay()
  const user = people.find(p => p.name === name.trim())
  if (!user || password !== (user.role === 'Teacher' ? 'TeacherLab11!2026' : 'RoomAdminLab11!2026'))
    fail(401, 'Неверный логин или пароль.')
  return {...user, token: 'mock-session-' + user.id}
}
const today = dateKey()
const seed = [
  [0,9,1,2,'Волейбол · общая группа','Closed','Разминка, техника передачи и командная игра.'],
  [0,9,2,4,'Силовая подготовка','InProgress','Круговая тренировка общей физической подготовки.'],
  [0,10,3,3,'Мобильность и растяжка','New','Групповое занятие по мобильности суставов.'],
  [0,11,1,2,'Баскетбол · игровая практика','New','Отработка командных взаимодействий и бросков.'],
  [0,12,4,null,'Техника единоборств','New','Тренировка техники перемещений и координации.'],
  [0,14,2,4,'Функциональная тренировка','New','Занятие на общую выносливость и координацию.'],
  [0,15,3,3,'Йога для начинающих','Cancelled','Занятие отменено, зал доступен для бронирования.'],
  [0,17,1,2,'Волейбол · вечерняя группа','New','Командная тренировка и учебная игра.'],
  [1,10,1,2,'Волейбол · тренировка','New','Практика подачи и приёма мяча.'],
  [1,12,3,3,'Групповая гимнастика','New','Занятие на координацию и гибкость.'],
]
let items = seed.map(([day,hour,hallId,assigneeUserId,title,status,description],i) => ({
  id: i+1, number: 'B-'+String(i+1).padStart(4,'0'), title, description, hallId, status,
  bookingDate: shiftDate(today,day), bookingTime: String(hour).padStart(2,'0')+':00:00',
  assigneeUserId, createdByUserId: 1,
}))
let nextId = items.length+1
const view = b => ({ ...b, hallName: rooms.find(r=>r.id===b.hallId)?.name,
  creatorName: people.find(p=>p.id===b.createdByUserId)?.name,
  assigneeName: people.find(p=>p.id===b.assigneeUserId)?.name || null })
const auth = u => { if (!u) fail(401, 'Требуется авторизация') }
const coordinator = u => { auth(u); if (u.role !== 'Teacher') fail(403,'Недостаточно прав') }
const find = id => items.find(i=>i.id===id) || fail(404,'Занятие не найдено')
export async function mockGetTickets(user) { await delay(); auth(user); return items.filter(b=>user.role==='Teacher'||b.assigneeUserId===user.id).map(view) }
export async function mockGetRooms(user) { await delay(); auth(user); return rooms.map(r=>({...r})) }
export async function mockGetAssignees(user) { await delay(); coordinator(user); return people.filter(p=>p.role==='RoomAdmin').map(({id,name})=>({id,name})) }
export async function mockGetTicket(user,id) { await delay(); auth(user); const b=find(id); if(user.role!=='Teacher'&&b.assigneeUserId!==user.id) fail(403,'Это занятие назначено не вам.'); return view(b) }
export async function mockCreateTicket(user,body) {
  await delay(); coordinator(user)
  if (body.force500) fail(500,'Сервер не смог обработать запрос')
  const title=body.title?.trim()||'', description=body.description?.trim()||''
  const hour=Number(body.bookingTime?.slice(0,2))
  if(title.length<5||title.length>80||description.length<10||description.length>500||
    !rooms.some(r=>r.id===body.hallId)||!/^\d{4}-\d{2}-\d{2}$/.test(body.bookingDate||'')||
    body.bookingDate<today||hour<8||hour>21||!/^\d{2}:00:00$/.test(body.bookingTime||'')) fail(400,'Проверьте поля и время занятия.')
  if(items.some(b=>b.hallId===body.hallId&&b.bookingDate===body.bookingDate&&b.status!=='Cancelled'&&overlaps(b.bookingTime,body.bookingTime))) fail(409,'Зал уже занят в выбранное время.')
  const id=nextId++
  const item={id,number:'B-'+String(id).padStart(4,'0'),title,description,hallId:body.hallId,bookingDate:body.bookingDate,bookingTime:body.bookingTime,status:'New',assigneeUserId:null,createdByUserId:user.id}
  items.push(item); return view(item)
}
export async function mockAssign(user,id,coach) {
  await delay(); coordinator(user); const b=find(id)
  if(b.status!=='New') fail(409,'Назначение возможно только для нового занятия.')
  if(!people.some(p=>p.id===coach&&p.role==='RoomAdmin')) fail(400,'Выберите тренера из справочника.')
  if(items.some(i=>i.id!==id&&i.assigneeUserId===coach&&i.bookingDate===b.bookingDate&&i.status!=='Cancelled'&&overlaps(i.bookingTime,b.bookingTime))) fail(409,'Тренер уже назначен на занятие в это время.')
  b.assigneeUserId=coach; return view(b)
}
export async function mockChangeStatus(user,id,status) {
  await delay(); auth(user); const b=find(id)
  if(!['New','InProgress','Closed','Cancelled'].includes(status)) fail(400,'Недопустимый статус')
  if(user.role==='Teacher') {
    if(b.createdByUserId!==user.id||status!=='Cancelled') fail(403,'Недостаточно прав')
    if(b.status!=='New') fail(409,'Отменить можно только запланированное занятие.')
  } else {
    if(!b.assigneeUserId&&status==='InProgress') fail(409,'Сначала назначьте тренера.')
    if(b.assigneeUserId!==user.id) fail(403,'Это занятие назначено не вам.')
    if(!(b.status==='New'&&['InProgress','Cancelled'].includes(status)||b.status==='InProgress'&&['Closed','Cancelled'].includes(status))) fail(409,'Такой переход статуса невозможен.')
  }
  b.status=status; return view(b)
}
