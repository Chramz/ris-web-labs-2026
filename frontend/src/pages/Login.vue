
<script setup>
import { ref } from 'vue'

const login = ref('')
const password = ref('')

function signIn() {
  alert('Демонстрационный вход выполнен!')
}
</script>

<template>
  <main>
    <h1>Вход в систему</h1>

    <form @submit.prevent="signIn">
      <label>Логин</label>
      <input v-model="login" required autofocus>

      <label>Пароль</label>
      <input v-model="password" type="password" required>

      <button type="submit">Войти</button>
    </form>
  </main>
</template>

<style scoped>
form {
  display: flex;
  flex-direction: column;
  gap: 10px;
  max-width: 350px;
}

input {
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
