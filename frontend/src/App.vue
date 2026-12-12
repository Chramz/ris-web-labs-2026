
<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <div class="container">
    <AppHeader />
    <router-view />
  </div>
</template>

<style>
body {
  margin: 0;
  padding: 20px;
  background: #f5f5f5;
  font-family: Arial, sans-serif;
  color: #222;
}

.container {
  max-width: 1100px;
  margin: 0 auto;
}

main {
  background: white;
  padding: 25px;
  border-radius: 8px;
}
</style>
