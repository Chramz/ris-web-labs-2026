
<template>
  <header class="header">
    <h2>Бронирование спортивного зала</h2>

    <nav>
      <router-link to="/">Список бронирований</router-link>
      <router-link to="/new">Создать бронирование</router-link>
      <router-link to="/login">Вход</router-link>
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
</style>
