
import { ref } from 'vue'

export const items = ref([])

export function setTickets(data) {
  items.value = data
}

export function addTicket(ticket) {
  items.value.push(ticket)
}
