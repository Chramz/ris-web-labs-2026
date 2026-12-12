
<script setup>
import { items } from '../ticketsStore'
import TicketTable from '../components/TicketTable.vue'
</script>

<template>
  <main>
    <h1>Список бронирований</h1>

    <p>Все созданные бронирования спортивного зала.</p>

    <TicketTable :items="items" />
  </main>
</template>
