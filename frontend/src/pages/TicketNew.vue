<script setup>
import { ref,computed,onMounted,watch } from 'vue'
import { useRoute,useRouter } from 'vue-router'
import { ArrowLeft, CalendarDays, Clock, CheckCircle2, Info, Plus, CircleAlert } from 'lucide-vue-next'
import RoomIcon from '../components/RoomIcon.vue'
import { getRooms,getTickets,createTicket } from '../api/tickets'
import { addTicket } from '../ticketsStore'
import { dateKey,dateLabel,hours,timeRange,overlaps } from '../utils/schedule'
const router=useRouter(),route=useRoute()
const today=dateKey()
const initialDate=String(route.query.date||today)
const form=ref({title:'',siteId:Number(route.query.room)||0,description:'',bookingDate:initialDate>=today&&/^\d{4}-\d{2}-\d{2}$/.test(initialDate)?initialDate:today,bookingTime:hours.includes(route.query.time)?route.query.time:''})
const rooms=ref([]),bookings=ref([]),errors=ref({}),isSubmitting=ref(false),submitError=ref(''),loadError=ref(''),loading=ref(true)
const selectedRoom=computed(()=>rooms.value.find(r=>r.id===form.value.siteId))
const occupied=computed(()=>bookings.value.filter(b=>b.hallId===form.value.siteId&&b.bookingDate===form.value.bookingDate&&b.status!=='Cancelled'))
const isBusy=time=>occupied.value.some(b=>overlaps(b.bookingTime,time))
watch(()=>[form.value.siteId,form.value.bookingDate],()=>{if(form.value.bookingTime&&isBusy(form.value.bookingTime))form.value.bookingTime=''})
async function load(){
  loading.value=true;loadError.value=''
  try{[rooms.value,bookings.value]=await Promise.all([getRooms(),getTickets()]);if(!rooms.value.some(r=>r.id===form.value.siteId))form.value.siteId=rooms.value[0]?.id||0;if(form.value.bookingTime&&isBusy(form.value.bookingTime))form.value.bookingTime=''}
  catch(e){loadError.value=e.message}finally{loading.value=false}
}
async function onCreate(){
  if(isSubmitting.value||loading.value||loadError.value)return
  errors.value={};submitError.value=''
  const f=form.value,title=f.title.trim(),description=f.description.trim()
  if(title.length<5||title.length>80)errors.value.title='Название должно содержать 5–80 символов.'
  if(!selectedRoom.value)errors.value.siteId='Выберите зал.'
  if(!f.bookingDate||f.bookingDate<today)errors.value.bookingDate='Укажите сегодняшнюю или будущую дату.'
  if(!hours.includes(f.bookingTime)||isBusy(f.bookingTime))errors.value.bookingTime='Выберите свободное время.'
  if(description.length<10||description.length>500)errors.value.description='Описание должно содержать 10–500 символов.'
  if(Object.keys(errors.value).length)return
  isSubmitting.value=true
  try{
    const created=await createTicket({...f,title,description})
    addTicket(created)
    router.push({path:'/',query:{date:created.bookingDate,booking:created.id}})
  }catch(e){submitError.value=e.message;if(e.status===409){await load();form.value.bookingTime=''}}
  finally{isSubmitting.value=false}
}
onMounted(load)
</script>
<template>
  <router-link class="back-link" to="/"><ArrowLeft :size="17"/> К расписанию</router-link>
  <div class="page-heading"><div><p class="eyebrow">РАСПИСАНИЕ / НОВОЕ ЗАНЯТИЕ</p><h1>Создать занятие</h1><p class="page-subtitle">Выберите зал, время и заполните программу тренировки.</p></div></div>
  <div v-if="loading" class="panel state-box"><span class="spinner"/> Загрузка свободных слотов…</div>
  <div v-else-if="loadError" class="panel state-box"><CircleAlert :size="32"/><p>{{loadError}}</p><button class="btn secondary" @click="load">Повторить</button></div>
  <form v-else class="create-layout" @submit.prevent="onCreate">
    <section class="panel form-panel">
      <h2>Основная информация</h2><div class="field"><label for="title">Название занятия</label><input id="title" v-model="form.title" maxlength="80" placeholder="Например, волейбол · вечерняя группа"><small v-if="errors.title" class="field-error">{{errors.title}}</small></div>
      <div class="field"><label for="siteId">Спортивный зал</label><select id="siteId" v-model.number="form.siteId"><option :value="0" disabled>Выберите зал</option><option v-for="room in rooms" :key="room.id" :value="room.id">{{room.name}}</option></select><small v-if="errors.siteId" class="field-error">{{errors.siteId}}</small></div>
      <div class="field"><label for="bookingDate">Дата занятия</label><input id="bookingDate" v-model="form.bookingDate" type="date" :min="today"><small v-if="errors.bookingDate" class="field-error">{{errors.bookingDate}}</small></div>
      <div class="field"><label>Время начала <span class="hint">60 мин</span></label><div class="slots"><button v-for="time in hours" :key="time" type="button" :disabled="isBusy(time)" :class="{chosen:form.bookingTime===time}" @click="form.bookingTime=time">{{time}}</button></div><small class="muted">Заблокированные слоты уже заняты.</small><small v-if="errors.bookingTime" class="field-error">{{errors.bookingTime}}</small></div>
      <div class="field"><label for="description">Описание / программа занятия</label><textarea id="description" v-model="form.description" maxlength="500" rows="4" placeholder="Цель, группа, особенности проведения…"></textarea><div class="field-bottom"><small v-if="errors.description" class="field-error">{{errors.description}}</small><small class="muted">{{form.description.length}} / 500</small></div></div>
      <div v-if="submitError" class="alert error" role="alert">{{submitError}}</div>
      <div class="form-footer"><router-link to="/" class="btn secondary">Отмена</router-link><button :disabled="isSubmitting" class="btn primary" type="submit"><Plus :size="19"/>{{isSubmitting?'Создаём…':'Создать занятие'}}</button></div>
    </section>
    <aside class="create-aside">
      <section class="panel summary-panel"><h2>Сводка бронирования</h2><div class="summary-room" v-if="selectedRoom"><RoomIcon :room="selectedRoom"/><strong>{{selectedRoom.name}}</strong></div><div class="summary-line"><CalendarDays :size="20"/><div><small>Дата</small><strong>{{form.bookingDate?dateLabel(form.bookingDate):'Не выбрана'}}</strong></div></div><div class="summary-line"><Clock :size="20"/><div><small>Время</small><strong>{{form.bookingTime?timeRange(form.bookingTime):'Не выбрано'}}</strong></div></div><div class="alert info"><Info :size="18"/><span>После создания вы сможете отдельно назначить тренера в карточке занятия.</span></div></section>
      <section class="panel steps-panel"><h2>Порядок работы</h2><div class="process-step"><span class="step-number current">1</span><div><strong>Создание занятия</strong><small>Проверка свободного слота</small></div></div><div class="process-step"><span class="step-number">2</span><div><strong>Назначение тренера</strong><small>Проверка его расписания</small></div></div><div class="process-step"><span class="step-number">3</span><div><strong>Проведение</strong><small>Тренер меняет статус</small></div></div></section>
    </aside>
  </form>
</template>
