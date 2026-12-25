<script setup>
import { ref,computed,onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { ArrowRight, CalendarDays, CircleAlert, Clock } from 'lucide-vue-next'
import { getRooms,getTickets } from '../api/tickets'
import { currentUser } from '../services/auth'
import { dateKey,roomTheme,ROLES,sessionCount } from '../utils/schedule'
import RoomIcon from '../components/RoomIcon.vue'
const rooms=ref([]),bookings=ref([]),loading=ref(true),error=ref('')
const router=useRouter(),today=dateKey()
const admin=computed(()=>currentUser.value?.role===ROLES.coordinator)
const count=room=>bookings.value.filter(b=>b.hallId===room.id&&b.bookingDate===today&&b.status!=='Cancelled').length
async function load(){loading.value=true;error.value='';try{[rooms.value,bookings.value]=await Promise.all([getRooms(),getTickets()])}catch(e){error.value=e.message}finally{loading.value=false}}
onMounted(load)
</script>
<template>
  <div class="page-heading"><div><p class="eyebrow">СПОРТИВНЫЙ КОМПЛЕКС / СПРАВОЧНИК</p><h1>Спортивные залы</h1><p class="page-subtitle">Площадки комплекса и {{admin?'их загрузка':'ваши назначения'}} на сегодня.</p></div></div>
  <div v-if="loading" class="panel state-box"><span class="spinner"/> Загрузка залов…</div>
  <div v-else-if="error" class="panel state-box"><CircleAlert/><p>{{error}}</p><button class="btn secondary" @click="load">Повторить</button></div>
  <div v-else class="rooms-grid">
    <article v-for="room in rooms" :key="room.id" class="panel room-card">
      <div class="room-card-art" :class="roomTheme(room).color"><RoomIcon :room="room"/><div class="room-lines"/></div>
      <div class="room-card-body"><h2>{{room.name}}</h2><p class="muted">{{roomTheme(room).description}}</p><div class="room-hours"><Clock :size="17"/> 08:00–22:00 <span>{{admin?sessionCount(count(room)):'Мои: '+sessionCount(count(room))}}</span></div>
        <div v-if="admin" class="occupancy"><div><span>Загрузка на сегодня</span><strong>{{Math.min(100,Math.round(count(room)/14*100))}}%</strong></div><div class="progress-track"><div :style="{width:Math.min(100,count(room)/14*100)+'%'}"/></div></div>
        <button class="btn secondary block" @click="router.push({path:'/',query:{date:today,room:room.id}})"><CalendarDays :size="17"/> Расписание зала <ArrowRight :size="17"/></button></div>
    </article>
  </div>
</template>
