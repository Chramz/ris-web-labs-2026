<script setup>
import { computed } from 'vue'
import { Plus } from 'lucide-vue-next'
import RoomIcon from './RoomIcon.vue'
import { hours, timeLabel, STATUSES, shortName, timeRange, overlaps } from '../utils/schedule'
const props=defineProps({rooms:Array,items:Array,allItems:Array,canCreate:Boolean})
const emit=defineEmits(['open','create'])
const slot = (room,time,items) => items.filter(b=>b.hallId===room.id && timeLabel(b.bookingTime)===time)
const visibleOther=computed(()=>props.items.filter(b=>!hours.includes(timeLabel(b.bookingTime))))
</script>
<template>
  <div class="schedule-wrap">
    <table class="schedule-grid">
      <thead><tr><th class="time-head">ВРЕМЯ</th><th v-for="room in rooms" :key="room.id"><div class="hall-heading"><RoomIcon :room="room" small/><span>{{room.name}}</span></div></th></tr></thead>
      <tbody><tr v-for="time in hours" :key="time"><th class="time-cell">{{time}}</th>
        <td v-for="room in rooms" :key="room.id">
          <button v-for="booking in slot(room,time,items)" :key="booking.id" class="session-card" :class="STATUSES[booking.status]?.css" @click="$emit('open',booking)">
            <span class="session-time">{{timeRange(booking.bookingTime)}}<span class="session-dot"/></span><strong>{{booking.title}}</strong><span class="session-coach">{{shortName(booking.assigneeName)}}</span>
          </button>
          <button v-if="canCreate&&!allItems.some(b=>b.hallId===room.id&&b.status!=='Cancelled'&&overlaps(b.bookingTime,time))" class="empty-slot" :aria-label="'Создать занятие: '+room.name+', '+time" @click="$emit('create',room.id,time)"><Plus :size="16"/></button>
          <div v-else-if="!slot(room,time,items).length" class="blank-slot"></div>
        </td>
      </tr></tbody>
    </table>
  </div>
  <div v-if="visibleOther.length" class="legacy-slots"><h4>Записи вне стандартных часов</h4><button v-for="b in visibleOther" :key="b.id" class="btn secondary" @click="$emit('open',b)">{{timeLabel(b.bookingTime)}} · {{b.title}} · {{b.hallName}}</button></div>
</template>
