<script setup>
import { ChevronRight } from 'lucide-vue-next'
import StatusBadge from './StatusBadge.vue'
import RoomIcon from './RoomIcon.vue'
import { dateLabel, timeRange, initials } from '../utils/schedule'
defineProps({items:{type:Array,required:true}})
defineEmits(['open'])
</script>
<template>
  <div class="table-wrap">
    <table class="booking-table">
      <thead><tr><th>Занятие / номер</th><th>Дата и время</th><th>Зал</th><th>Тренер</th><th>Статус</th><th><span class="sr-only">Действия</span></th></tr></thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td><button class="text-btn title-link" @click="$emit('open',item)">{{item.title}}</button><span class="subline">{{item.number}} · ID {{item.id}}</span></td>
          <td><strong>{{dateLabel(item.bookingDate,{day:'numeric',month:'short'})}}</strong><span class="subline">{{timeRange(item.bookingTime)}}</span></td>
          <td><div class="inline-room"><RoomIcon :room="item" small/><span>{{item.hallName}}</span></div></td>
          <td><div v-if="item.assigneeName" class="person"><span class="avatar small">{{initials(item.assigneeName)}}</span>{{item.assigneeName}}</div><span v-else class="needs-assignment">Не назначен</span></td>
          <td><StatusBadge :status="item.status"/></td>
          <td><button class="icon-btn" aria-label="Открыть занятие" @click="$emit('open',item)"><ChevronRight :size="20"/></button></td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
