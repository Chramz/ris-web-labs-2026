
<script setup>
defineProps({
  items: {
    type: Array,
    required: true
  },
  assignees: {
    type: Array,
    default: () => []
  },
  role: {
    type: String,
    default: ''
  }
})

defineEmits(['assign', 'change-status'])
</script>

<template>
  <table>
    <thead>
      <tr>
        <th>Номер</th>
        <th>Название</th>
        <th>ID зала</th>
        <th>Описание</th>
        <th>Статус</th>
        <th>Исполнитель</th>
        <th>Действие</th>
      </tr>
    </thead>

    <tbody>
      <tr v-for="item in items" :key="item.id">
        <td>{{ item.number }}</td>
        <td>{{ item.title }}</td>
        <td>{{ item.siteId }}</td>
        <td>{{ item.description }}</td>
        <td>{{ item.status }}</td>

        <td>
          <select
            v-if="role === 'Teacher'"
            :value="item.assigneeUserId || ''"
            @change="$emit('assign', item.id, Number($event.target.value))"
          >
            <option value="" disabled>Выбрать исполнителя</option>
            <option
              v-for="person in assignees"
              :key="person.id"
              :value="person.id"
            >
              {{ person.name }}
            </option>
          </select>

          <span v-else>
            {{ item.assigneeUserId || 'Не назначен' }}
          </span>
        </td>

        <td>
          <button
            v-if="role === 'RoomAdmin' && item.status === 'New'"
            type="button"
            @click="$emit('change-status', item.id, 'InProgress')"
          >
            Начать выполнение
          </button>

          <span v-else-if="role === 'RoomAdmin'">
            —
          </span>
        </td>
      </tr>
    </tbody>
  </table>
</template>

<style scoped>
table {
  width: 100%;
  border-collapse: collapse;
  background: white;
}

th,
td {
  border: 1px solid #ccc;
  padding: 12px;
  text-align: left;
}

th {
  background: #e3f2fd;
}

select,
button {
  padding: 8px;
}
</style>
