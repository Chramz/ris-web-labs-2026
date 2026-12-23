
<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../services/auth'

const router = useRouter()

const loginName = ref('')
const password = ref('')
const errorMessage = ref('')
const isLoading = ref(false)

async function signIn() {
  errorMessage.value = ''
  isLoading.value = true

  try {
    await login(loginName.value, password.value)
    router.push('/')
  } catch (error) {
    if (error.status === 401) {
      errorMessage.value = 'Неверный логин или пароль.'
    } else {
      errorMessage.value = 'Не удалось подключиться к серверу.'
    }
  } finally {
    isLoading.value = false
  }
}
</script>

<template>
  <main>
    <h1>Вход в систему</h1>

    <form @submit.prevent="signIn">
      <label for="login">Логин</label>
      <input
        id="login"
        v-model="loginName"
        required
        autofocus
      >

      <label for="password">Пароль</label>
      <input
        id="password"
        v-model="password"
        type="password"
        required
      >

      <p v-if="errorMessage" class="error">
        {{ errorMessage }}
      </p>

      <button type="submit" :disabled="isLoading">
        {{ isLoading ? 'Вход...' : 'Войти' }}
      </button>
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

.error {
  color: red;
}
</style>
