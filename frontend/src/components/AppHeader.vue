
<script setup>
import { computed } from 'vue'
import { useRouter } from 'vue-router'
import { getUser, isAuthenticated, logout } from '../services/auth'

const router = useRouter()

const user = computed(() => getUser())
const authorized = computed(() => isAuthenticated())

function signOut() {
  logout()
  router.push('/login')
}
</script>

<template>
  <header class="header">
    <h2>Бронирование спортивного зала</h2>

    <nav>
      <router-link v-if="authorized" to="/">
        Список бронирований
      </router-link>

      <router-link
        v-if="authorized && user?.role === 'Teacher'"
        to="/new"
      >
        Создать бронирование
      </router-link>

      <router-link v-if="!authorized" to="/login">
        Вход
      </router-link>

      <span v-if="authorized" class="user">
        {{ user?.name }} ({{ user?.role }})
      </span>

      <button v-if="authorized" type="button" @click="signOut">
        Выйти
      </button>
    </nav>
  </header>
</template>

<style scoped>
.header {
  background: #1976d2;
  color: white;
  padding: 20px;
  border-radius: 8px;
  margin-bottom: 25px;
}

.header h2 {
  margin-top: 0;
}

nav {
  display: flex;
  align-items: center;
  gap: 20px;
  flex-wrap: wrap;
}

nav a {
  color: white;
  text-decoration: none;
}

nav a.router-link-active {
  font-weight: bold;
  text-decoration: underline;
}

.user {
  margin-left: auto;
}

button {
  padding: 8px 12px;
  cursor: pointer;
}
</style>
