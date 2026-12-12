
<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { items } from '../ticketsStore'

const router = useRouter()

const title = ref('')
const roomId = ref(1)
const date = ref('')
const time = ref('')
const description = ref('')

function createBooking() {
  const newBooking = {
    id: Date.now(),
    number: 'Б-' + (items.value.length + 101),
    title: title.value,
    roomId: roomId.value,
    date: date.value,
    time: time.value,
    description: description.value,
    status: 'New'
  }

  items.value.push(newBooking)

  alert('Бронирование успешно добавлено!')

  router.push('/')
}
</script>

<template>
  <main>
    <h1>Создание бронирования</h1>

    <form @submit.prevent="createBooking">
      <label>Название бронирования</label>
      <input v-model="title" required autofocus>

      <label>Номер зала</label>
      <input v-model.number="roomId" type="number" min="1" required>

      <label>Дата</label>
      <input v-model="date" type="date" required>

      <label>Время</label>
      <input v-model="time" type="time" required>

      <label>Описание</label>
      <textarea v-model="description"></textarea>

      <button type="submit">Создать бронирование</button>
    </form>
  </main>
</template>

<style scoped>
form {
  display: flex;
  flex-direction: column;
  gap: 10px;
  max-width: 450px;
}

input, textarea {
  padding: 10px;
  border: 1px solid #aaa;
  border-radius: 5px;
}

button {
  padding: 12px;
  background: #1976d2;
  color: white;
  border: none;
  border-radius: 5px;
  cursor: pointer;
}
</style>
