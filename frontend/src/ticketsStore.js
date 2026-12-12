
import { ref } from 'vue'

export const items = ref([
  {
    id: 1,
    number: 'Б-101',
    title: 'Волейбол, группа ТРИС-2-23',
    siteId: 1,
    description: 'Тренировка по волейболу',
    status: 'New'
  },
  {
    id: 2,
    number: 'Б-102',
    title: 'Тренировка по баскетболу',
    siteId: 2,
    description: 'Занятие по баскетболу',
    status: 'InProgress'
  }
])

export let nextId = 3

export function addItem(title, siteId, description) {
  const newItem = {
    id: nextId,
    number: `TMP-${nextId}`,
    title,
    siteId,
    description,
    status: 'New'
  }

  items.value.push(newItem)

  nextId++

  return newItem
}
