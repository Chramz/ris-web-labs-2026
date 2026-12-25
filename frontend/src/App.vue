<script setup>
import { useRoute } from 'vue-router'
import AppHeader from './components/AppHeader.vue'
const route = useRoute()
</script>
<template>
  <div v-if="route.path==='/login'" class="login-layout"><router-view/></div>
  <div v-else class="app-shell">
    <AppHeader/>
    <main class="workspace"><router-view/></main>
  </div>
</template>
<style src="./style.css"></style>
