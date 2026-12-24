
<script setup>
import { ref, onMounted } from 'vue'
import { items, setTickets } from '../ticketsStore'
import {
  getTickets,
  getAssignees,
  assignTicket,
  changeTicketStatus
} from '../api/tickets'
import { getUser } from '../services/auth'
import TicketTable from '../components/TicketTable.vue'

const screen = ref('loading')
const errorMessage = ref('')
const assignees = ref([])
const user = getUser()

async function loadTickets() {
  screen.value = 'loading'
  errorMessage.value = ''

  try {
    const data = await getTickets()
    setTickets(data)

    if (user?.role === 'Teacher') {
      assignees.value = await getAssignees()
    }

    screen.value = data.length === 0 ? 'empty' : 'data'
  } catch (error) {
    screen.value = 'error'
    errorMessage.value = error.message || 'Не удалось загрузить данные'
  }
}

async function assign(id, assigneeUserId) {
  try {
    await assignTicket(id, assigneeUserId)
    await loadTickets()
  } catch (error) {
    alert(error.message || 'Не удалось назначить исполнителя')
  }
}

async function changeStatus(id, status) {
  try {
    await changeTicketStatus(id, status)
    await loadTickets()
  } catch (error) {
    alert(error.message || 'Не удалось изменить статус')
  }
}

onMounted(loadTickets)
</script>

<template>
  <main>
    <h1>Список бронирований</h1>

    <p v-if="screen === 'loading'">
      Загрузка...
    </p>

    <p v-else-if="screen === 'empty'">
      Записей пока нет.
    </p>

    <div v-else-if="screen === 'data'">
      <TicketTable
        :items="items"
        :assignees="assignees"
        :role="user?.role"
        @assign="assign"
        @change-status="changeStatus"
      />
    </div>

    <div v-else-if="screen === 'error'">
      <p class="error">{{ errorMessage }}</p>

      <button type="button" @click="loadTickets">
        Повторить загрузку
      </button>
    </div>
  </main>
</template>

<style scoped>
.error {
  color: red;
}

button {
  padding: 10px 15px;
  background: #1976d2;
  color: white;
  border: none;
  border-radius: 5px;
  cursor: pointer;
}
</style>
