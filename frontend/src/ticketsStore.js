
import { ref } from 'vue'

export const items = ref([
  {
    id: 1,
    number: 'Б-101',
    title: 'Волейбол, группа ТРИС-2-23',
    roomId: 1,
    date: '2026-12-15',
    time: '14:00',
    description: 'Тренировка по волейболу',
    status: 'New'
  },
  {
    id: 2,
    number: 'Б-102',
    title: 'Тренировка по баскетболу',
    roomId: 2,
    date: '2026-12-16',
    time: '16:00',
    description: 'Занятие по баскетболу',
    status: 'InProgress'
  }
])
