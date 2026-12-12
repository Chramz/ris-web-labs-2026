
<script setup>
import { ref } from 'vue'

const currentScreen = ref('list')

const bookings = ref([
  {
    id: 1,
    number: 'Б-101',
    title: 'Волейбол, группа ТРИС-2-23',
    roomId: 1,
    date: '2026-12-15',
    time: '14:00',
    status: 'New'
  },
  {
    id: 2,
    number: 'Б-102',
    title: 'Тренировка по баскетболу',
    roomId: 2,
    date: '2026-12-16',
    time: '16:00',
    status: 'InProgress'
  }
])

const form = ref({
  title: '',
  roomId: 1,
  date: '',
  time: '',
  description: ''
})

const login = ref('')
const password = ref('')

function createBooking() {
  const newId = bookings.value.length + 1

  bookings.value.push({
    id: newId,
    number: `Б-${100 + newId}`,
    title: form.value.title,
    roomId: Number(form.value.roomId),
    date: form.value.date,
    time: form.value.time,
    status: 'New'
  })

  form.value = {
    title: '',
    roomId: 1,
    date: '',
    time: '',
    description: ''
  }

  currentScreen.value = 'list'
}

function signIn() {
  alert('Демонстрационная форма входа')
}
</script>

<template>
  <main class="container">
    <header class="header">
      <h1>Бронирование спортивного зала</h1>
      <p>Информационная система бронирования</p>
    </header>

    <nav class="navigation">
      <button
        type="button"
        @click="currentScreen = 'list'"
        :class="{ active: currentScreen === 'list' }"
      >
        Список броней
      </button>

      <button
        type="button"
        @click="currentScreen = 'new'"
        :class="{ active: currentScreen === 'new' }"
      >
        Создать бронь
      </button>

      <button
        type="button"
        @click="currentScreen = 'login'"
        :class="{ active: currentScreen === 'login' }"
      >
        Вход
      </button>
    </nav>

    <section v-if="currentScreen === 'list'" class="content">
      <h2>Список бронирований</h2>

      <table>
        <thead>
          <tr>
            <th>Номер</th>
            <th>Тема</th>
            <th>Номер зала</th>
            <th>Дата</th>
            <th>Время</th>
            <th>Статус</th>
          </tr>
        </thead>

        <tbody>
          <tr v-for="booking in bookings" :key="booking.id">
            <td>{{ booking.number }}</td>
            <td>{{ booking.title }}</td>
            <td>{{ booking.roomId }}</td>
            <td>{{ booking.date }}</td>
            <td>{{ booking.time }}</td>
            <td>{{ booking.status }}</td>
          </tr>
        </tbody>
      </table>
    </section>

    <section v-else-if="currentScreen === 'new'" class="content">
      <h2>Создание бронирования</h2>

      <form @submit.prevent="createBooking">
        <label for="title">Тема бронирования (5–80 символов)</label>
        <input
          id="title"
          name="title"
          v-model="form.title"
          minlength="5"
          maxlength="80"
          required
          autofocus
        />

        <label for="roomId">Номер спортивного зала</label>
        <input
          id="roomId"
          name="roomId"
          type="number"
          v-model="form.roomId"
          min="1"
          required
        />

        <label for="date">Дата бронирования</label>
        <input
          id="date"
          name="date"
          type="date"
          v-model="form.date"
          required
        />

        <label for="time">Время бронирования</label>
        <input
          id="time"
          name="time"
          type="time"
          v-model="form.time"
          required
        />

        <label for="description">Описание (10–500 символов)</label>
        <textarea
          id="description"
          name="description"
          v-model="form.description"
          minlength="10"
          maxlength="500"
          required
        ></textarea>

        <button type="submit" class="submit-button">
          Создать
        </button>
      </form>
    </section>

    <section v-else-if="currentScreen === 'login'" class="content login">
      <h2>Вход в систему</h2>

      <form @submit.prevent="signIn">
        <label for="login">Логин</label>
        <input
          id="login"
          name="login"
          v-model="login"
          required
        />

        <label for="password">Пароль</label>
        <input
          id="password"
          name="password"
          type="password"
          v-model="password"
          required
        />

        <button type="submit" class="submit-button">
          Войти
        </button>
      </form>
    </section>

    <footer>
      <p>Лабораторная работа №3 · РИС</p>
    </footer>
  </main>
</template>

<style>
* {
  box-sizing: border-box;
}

body {
  margin: 0;
  background: #f1f4f8;
  color: #263238;
  font-family: Arial, sans-serif;
}

.container {
  max-width: 1100px;
  margin: 40px auto;
  padding: 20px;
}

.header {
  background: #1976d2;
  color: white;
  padding: 25px;
  border-radius: 10px;
  text-align: center;
}

.header h1 {
  margin: 0 0 10px;
}

.header p {
  margin: 0;
}

.navigation {
  display: flex;
  gap: 10px;
  margin: 20px 0;
  flex-wrap: wrap;
}

button {
  padding: 12px 20px;
  border: none;
  border-radius: 6px;
  background: #e0e7ef;
  cursor: pointer;
  font-size: 15px;
}

.navigation button.active,
.submit-button {
  background: #1976d2;
  color: white;
}

button:hover {
  opacity: 0.85;
}

.content {
  background: white;
  padding: 25px;
  border-radius: 10px;
  box-shadow: 0 2px 8px #00000012;
}

h2 {
  margin-top: 0;
  color: #1565c0;
}

table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 20px;
}

th, td {
  border: 1px solid #dce2e8;
  padding: 12px;
  text-align: left;
}

th {
  background: #eaf2fb;
}

form {
  display: flex;
  flex-direction: column;
  gap: 10px;
  max-width: 550px;
}

label {
  font-weight: bold;
  margin-top: 8px;
}

input, textarea {
  width: 100%;
  padding: 11px;
  border: 1px solid #b9c5d0;
  border-radius: 5px;
  font-size: 15px;
}

textarea {
  min-height: 100px;
  resize: vertical;
}

.submit-button {
  margin-top: 15px;
}

.login {
  max-width: 600px;
}

footer {
  text-align: center;
  color: #718096;
  margin-top: 25px;
}

@media (max-width: 700px) {
  .container {
    margin: 10px auto;
    padding: 10px;
  }

  .content {
    overflow-x: auto;
  }

  table {
    min-width: 700px;
  }
}
</style>
