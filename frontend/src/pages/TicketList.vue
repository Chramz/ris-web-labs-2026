<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { CalendarDays, ChevronLeft, ChevronRight, Plus, Search, LayoutGrid, List, RefreshCw, Clock, UsersRound, CheckCircle2, CircleAlert, CalendarX, SlidersHorizontal, X } from 'lucide-vue-next'
import { items,setTickets } from '../ticketsStore'
import { getTickets, getAssignees, getRooms, assignTicket, changeTicketStatus } from '../api/tickets'
import { currentUser } from '../services/auth'
import { dateKey,shiftDate,dateLabel,timeLabel,STATUSES,ROLES,sessionCount } from '../utils/schedule'
import TicketTable from '../components/TicketTable.vue'
import ScheduleGrid from '../components/ScheduleGrid.vue'
import BookingDetail from '../components/BookingDetail.vue'

const router=useRouter(),route=useRoute()
const selectedDate=ref(/^\d{4}-\d{2}-\d{2}$/.test(String(route.query.date))?String(route.query.date):dateKey())
const view=ref('schedule'), statusFilter=ref('all'), roomFilter=ref(route.query.room?Number(route.query.room):0), search=ref(''), screen=ref('loading'), errorMessage=ref('')
const rooms=ref([]),assignees=ref([]),selectedId=ref(null),busy=ref(false),actionError=ref(''),notice=ref('')
const user=currentUser
const isAdmin=computed(()=>user.value?.role===ROLES.coordinator)
const daily=computed(()=>items.value.filter(b=>b.bookingDate===selectedDate.value))
const pending=computed(()=>daily.value.filter(b=>b.status==='New'&&!b.assigneeUserId).length)
const active=computed(()=>daily.value.filter(b=>b.status==='InProgress').length)
const complete=computed(()=>daily.value.filter(b=>b.status==='Closed').length)
const booked=computed(()=>daily.value.filter(b=>b.status!=='Cancelled').length)
const shownRooms=computed(()=>rooms.value.filter(r=>!roomFilter.value||r.id===roomFilter.value))
const filtered=computed(()=>daily.value.filter(b=>
  (!roomFilter.value||b.hallId===roomFilter.value)&&
  (statusFilter.value==='all'||(statusFilter.value==='unassigned'?b.status==='New'&&!b.assigneeUserId:b.status===statusFilter.value))&&
  (!search.value.trim()||[b.title,b.hallName,b.number,b.assigneeName,b.description].some(v=>v?.toLowerCase().includes(search.value.trim().toLowerCase())))
).sort((a,b)=>a.bookingTime.localeCompare(b.bookingTime)||a.hallId-b.hallId))
const selected=computed(()=>items.value.find(b=>b.id===selectedId.value)||null)
const canCreate=computed(()=>isAdmin.value&&selectedDate.value>=dateKey())
const dateText=computed(()=>dateLabel(selectedDate.value,{weekday:'long',day:'numeric',month:'long'}))
async function loadTickets(){
  screen.value='loading';errorMessage.value=''
  try{
    const [data,roomData,people]=await Promise.all([getTickets(),getRooms(),isAdmin.value?getAssignees():Promise.resolve([])])
    setTickets(data);rooms.value=roomData;assignees.value=people
    screen.value=data.length?'data':'empty'
    if(route.query.booking&&data.some(b=>b.id===Number(route.query.booking))) open(data.find(b=>b.id===Number(route.query.booking)))
  }catch(e){screen.value='error';errorMessage.value=e.message}
}
function open(b){selectedId.value=b.id;actionError.value=''}
function close(){selectedId.value=null;actionError.value=''}
function create(room,time){router.push({path:'/new',query:{date:selectedDate.value,...(room?{room,time}: {})}})}
function resetFilters(){search.value='';roomFilter.value=0;statusFilter.value='all'}
function setDate(d){selectedDate.value=d;close();notice.value=''}
async function change(action,id,value,message) {
  if(busy.value)return
  actionError.value='';busy.value=true
  try {
    const updated=await action(id,value)
    setTickets(items.value.map(b=>b.id===id?updated:b))
    notice.value=message
  }catch(e){actionError.value=e.message}
  finally{busy.value=false}
}
onMounted(loadTickets)
</script>
<template>
  <div class="page-heading">
    <div><p class="eyebrow">СПОРТИВНЫЙ КОМПЛЕКС / {{isAdmin?'АДМИНИСТРАТОР':'ТРЕНЕР'}}</p><h1>{{isAdmin?'Расписание занятий':'Мои тренировки'}}</h1><p class="page-subtitle">{{isAdmin?'Управляйте загрузкой залов и назначением тренеров.':'Следите за своим расписанием и отмечайте проведение занятий.'}}</p></div>
    <button v-if="isAdmin" class="btn primary" @click="create()"><Plus :size="20"/> Создать занятие</button>
  </div>
  <div v-if="screen==='loading'" class="panel state-box"><span class="spinner"/> Загрузка расписания…</div>
  <div v-else-if="screen==='error'" class="panel state-box"><CircleAlert :size="30"/><h3>Не удалось загрузить расписание</h3><p>{{errorMessage}}</p><button class="btn secondary" @click="loadTickets"><RefreshCw :size="16"/> Повторить</button></div>
  <template v-else>
    <section class="metric-grid" aria-label="Сводка выбранного дня">
      <article class="metric"><div class="metric-top"><span>Занятий на день</span><span class="metric-icon green"><CalendarDays/></span></div><div class="metric-value">{{booked}}</div><small>{{dateLabel(selectedDate,{day:'numeric',month:'long'})}} · без отменённых</small></article>
      <article v-if="isAdmin" class="metric"><div class="metric-top"><span>Без тренера</span><span class="metric-icon amber"><UsersRound/></span></div><div class="metric-value">{{pending}}</div><button class="text-btn metric-link" @click="statusFilter='unassigned';view='list'">Показать ожидающие →</button></article>
      <article v-else class="metric"><div class="metric-top"><span>Запланировано</span><span class="metric-icon amber"><CalendarDays/></span></div><div class="metric-value">{{daily.filter(b=>b.status==='New').length}}</div><small>Предстоящие занятия</small></article>
      <article class="metric"><div class="metric-top"><span>В процессе</span><span class="metric-icon blue"><Clock/></span></div><div class="metric-value">{{active}}</div><small>Занятия начаты</small></article>
      <article class="metric"><div class="metric-top"><span>Завершено</span><span class="metric-icon violet"><CheckCircle2/></span></div><div class="metric-value">{{complete}}</div><small>Отмечены тренерами</small></article>
    </section>
    <div v-if="notice" class="alert success notice"><CheckCircle2 :size="18"/>{{notice}}<button class="icon-btn" aria-label="Закрыть уведомление" @click="notice=''"><X :size="17"/></button></div>
    <section class="panel schedule-panel">
      <div class="panel-heading"><div><h2>План на день</h2><p class="muted">{{dateText}}</p></div><div class="segmented"><button :class="{selected:view==='schedule'}" @click="view='schedule'"><LayoutGrid :size="17"/> Сетка</button><button :class="{selected:view==='list'}" @click="view='list'"><List :size="18"/> Список</button></div></div>
      <div class="schedule-toolbar">
        <div class="date-controls"><button class="icon-btn bordered" aria-label="Предыдущий день" @click="setDate(shiftDate(selectedDate,-1))"><ChevronLeft :size="18"/></button><input aria-label="Дата расписания" type="date" :value="selectedDate" @change="$event.target.value&&setDate($event.target.value)"><button class="icon-btn bordered" aria-label="Следующий день" @click="setDate(shiftDate(selectedDate,1))"><ChevronRight :size="18"/></button><button class="btn secondary today-btn" @click="setDate(dateKey())">Сегодня</button></div>
        <div class="filters"><div class="search-input"><Search :size="18"/><input v-model="search" aria-label="Поиск занятий" placeholder="Поиск занятий…"></div><select v-model.number="roomFilter" aria-label="Фильтр по залу"><option :value="0">Все залы</option><option v-for="r in rooms" :key="r.id" :value="r.id">{{r.name}}</option></select><select v-model="statusFilter" aria-label="Фильтр по статусу"><option value="all">Все статусы</option><option v-if="isAdmin" value="unassigned">Без тренера</option><option v-for="(s,key) in STATUSES" :key="key" :value="key">{{s.label}}</option></select><button v-if="search||roomFilter||statusFilter!=='all'" class="icon-btn bordered" title="Сбросить фильтры" aria-label="Сбросить фильтры" @click="resetFilters"><X :size="17"/></button></div>
      </div>
      <div class="calendar-label"><span>{{screen==='empty'?'Записей пока нет':filtered.length===0?'На эту дату нет подходящих занятий':sessionCount(filtered.length)+' в выбранном представлении'}}</span><div class="legend"><span v-for="s in STATUSES" :key="s.css"><i :class="s.css"/>{{s.label}}</span></div></div>
      <div v-if="view==='list'&&filtered.length===0" class="state-box"><CalendarX :size="34"/><h3>{{screen==='empty'?'Записей пока нет':'На эту дату нет подходящих занятий'}}</h3><p>Измените дату или фильтры{{isAdmin?' либо создайте занятие':''}}.</p><button v-if="canCreate" class="btn primary" @click="create()"><Plus :size="18"/> Создать занятие</button></div>
      <TicketTable v-else-if="view==='list'" :items="filtered" @open="open"/>
      <ScheduleGrid v-else :rooms="shownRooms" :items="filtered" :all-items="daily" :can-create="canCreate" @open="open" @create="create"/>
      <div class="panel-foot"><span>Продолжительность занятия — 60 минут.</span><span v-if="isAdmin">Нажмите свободную ячейку, чтобы запланировать занятие.</span><span v-else>В расписании показаны только ваши назначения.</span></div>
    </section>
    <BookingDetail v-if="selected" :booking="selected" :user="user" :assignees="assignees" :busy="busy" :error="actionError" @close="close" @assign="(id,coach)=>change(assignTicket,id,coach,'Тренер назначен.')" @status="(id,status)=>change(changeTicketStatus,id,status,'Статус занятия обновлён.')"/>
  </template>
</template>
