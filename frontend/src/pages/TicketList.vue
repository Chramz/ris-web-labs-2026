
<script setup>
import { ref, onMounted } from 'vue'
import { items, setTickets } from '../ticketsStore'
import { getTickets } from '../api/tickets'
import TicketTable from '../components/TicketTable.vue'

const screen = ref('loading')
const errorMessage = ref('')

async function loadTickets() {
  screen.value = 'loading'
  errorMessage.value = ''

  try {
    const data = await getTickets()

    setTickets(data)

    if (data.length === 0) {
      screen.value = 'empty'
    } else {
      screen.value = 'data'
    }
  } catch (error) {
    screen.value = 'error'

    if (error.status) {
      errorMessage.value = `Ошибка сервера: ${error.status}`
    } else {
      errorMessage.value = 'Нет связи с сервером'
    }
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
      <TicketTable :items="items" />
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
