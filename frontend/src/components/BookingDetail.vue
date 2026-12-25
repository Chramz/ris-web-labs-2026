<script setup>
import { ref, watch, computed, onMounted, onBeforeUnmount } from 'vue'
import { X, CalendarDays, Clock, MapPin, UserRound, CheckCircle2, Play, Ban, FileText } from 'lucide-vue-next'
import { dateLabel, timeRange, ROLES } from '../utils/schedule'
import StatusBadge from './StatusBadge.vue'
const props=defineProps({booking:Object,assignees:Array,user:Object,busy:Boolean,error:String})
const emit=defineEmits(['close','assign','status'])
const coach=ref('')
watch(()=>props.booking, b=>{coach.value=b?.assigneeUserId||''},{immediate:true})
const isAdmin=computed(()=>props.user?.role===ROLES.coordinator)
const ownCoach=computed(()=>!isAdmin.value&&props.booking?.assigneeUserId===props.user?.id)
const canCancel=computed(()=>props.booking&&(isAdmin.value?props.user?.id===props.booking.createdByUserId&&props.booking.status==='New':ownCoach.value&&['New','InProgress'].includes(props.booking.status)))
const confirmCancel=ref(false)
watch(()=>props.booking?.id,()=>confirmCancel.value=false)
function keydown(e){if(e.key==='Escape')emit('close')}
onMounted(()=>document.addEventListener('keydown',keydown))
onBeforeUnmount(()=>document.removeEventListener('keydown',keydown))
</script>
<template>
  <Teleport to="body"><div v-if="booking" class="overlay" @click.self="$emit('close')">
    <section class="detail-drawer" role="dialog" aria-modal="true" aria-labelledby="detail-title">
      <div class="drawer-header"><div><p class="eyebrow">{{booking.number}} · ID {{booking.id}}</p><h2 id="detail-title">Карточка занятия</h2></div><button class="icon-btn" aria-label="Закрыть" @click="$emit('close')"><X :size="24"/></button></div>
      <div class="drawer-body">
        <StatusBadge :status="booking.status"/><h3 class="detail-title">{{booking.title}}</h3>
        <div class="detail-info">
          <div><CalendarDays/><span>Дата<strong>{{dateLabel(booking.bookingDate)}}</strong></span></div>
          <div><Clock/><span>Время<strong>{{timeRange(booking.bookingTime)}}</strong></span></div>
          <div><MapPin/><span>Спортивный зал<strong>{{booking.hallName}}</strong></span></div>
          <div><UserRound/><span>Тренер<strong>{{booking.assigneeName||'Не назначен'}}</strong></span></div>
        </div>
        <div class="detail-description"><h4><FileText :size="17"/> Описание</h4><p>{{booking.description}}</p><small>Создал: {{booking.creatorName}}</small></div>
        <div v-if="isAdmin&&booking.status==='New'" class="action-card"><h4>Назначение тренера</h4><p>Назначьте ответственного за проведение занятия.</p><label for="coach">Тренер</label><select id="coach" v-model.number="coach"><option value="" disabled>Выберите тренера</option><option v-for="person in assignees" :key="person.id" :value="person.id">{{person.name}}</option></select><button class="btn primary block" :disabled="busy||!coach||coach===booking.assigneeUserId" @click="$emit('assign',booking.id,coach)">{{busy?'Сохранение…':'Назначить тренера'}}</button></div>
        <div v-if="ownCoach&&booking.status==='New'" class="action-card"><h4>Готовы начать?</h4><p>Отметьте начало занятия, чтобы администратор видел актуальный статус.</p><button class="btn primary block" :disabled="busy" @click="$emit('status',booking.id,'InProgress')"><Play :size="17"/> Начать занятие</button></div>
        <div v-if="ownCoach&&booking.status==='InProgress'" class="action-card"><h4>Занятие в процессе</h4><p>После окончания отметьте его завершённым.</p><button class="btn primary block" :disabled="busy" @click="$emit('status',booking.id,'Closed')"><CheckCircle2 :size="18"/> Завершить занятие</button></div>
        <div v-if="error" class="alert error" role="alert">{{error}}</div>
        <div v-if="canCancel" class="cancel-area">
          <button v-if="!confirmCancel" class="btn danger-outline block" :disabled="busy" @click="confirmCancel=true"><Ban :size="17"/> Отменить занятие</button>
          <div v-else class="alert warning"><p>Отменить занятие? Зал освободится для новой брони.</p><div class="row"><button class="btn danger" :disabled="busy" @click="$emit('status',booking.id,'Cancelled');confirmCancel=false">Подтвердить</button><button class="btn secondary" @click="confirmCancel=false">Назад</button></div></div>
        </div>
      </div>
    </section>
  </div></Teleport>
</template>
