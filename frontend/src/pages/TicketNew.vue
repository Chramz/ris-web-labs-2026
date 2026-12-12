
<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { addItem } from '../ticketsStore'

const router = useRouter()

const form = ref({
  title: '',
  siteId: 1,
  description: ''
})

const errors = ref({
  title: '',
  siteId: '',
  description: ''
})

function onCreate() {
  // Сбрасываем старые ошибки
  errors.value = {
    title: '',
    siteId: '',
    description: ''
  }

  // Проверка названия
  const title = form.value.title.trim()

  if (title.length < 5 || title.length > 80) {
    errors.value.title = 'Тема должна содержать от 5 до 80 символов'
  }

  // Проверка номера зала
  const siteId = form.value.siteId

  if (!Number.isInteger(siteId) || siteId <= 0) {
    errors.value.siteId = 'ID зала должен быть целым числом больше нуля'
  }

  // Проверка описания
  const description = form.value.description.trim()

  if (description.length < 10 || description.length > 500) {
    errors.value.description = 'Описание должно содержать от 10 до 500 символов'
  }

  // Если есть ошибки, прекращаем создание
  if (
    errors.value.title ||
    errors.value.siteId ||
    errors.value.description
  ) {
    return
  }

  // Добавляем запись в общий массив
  addItem(title, siteId, description)

  // Очищаем форму
  form.value = {
    title: '',
    siteId: 1,
    description: ''
  }

  // Переходим к списку
  router.push('/')
}
</script>

<template>
  <main>
    <h1>Создание бронирования</h1>

    <form @submit.prevent="onCreate">
      <label for="title">Название бронирования</label>

      <input
        id="title"
        v-model="form.title"
        type="text"
        autofocus
      >

      <p v-if="errors.title" class="error">
        {{ errors.title }}
      </p>

      <label for="siteId">ID спортивного зала</label>

      <input
        id="siteId"
        v-model.number="form.siteId"
        type="number"
        min="1"
      >

      <p v-if="errors.siteId" class="error">
        {{ errors.siteId }}
      </p>

      <label for="description">Описание</label>

      <textarea
        id="description"
        v-model="form.description"
        rows="4"
      ></textarea>

      <p v-if="errors.description" class="error">
        {{ errors.description }}
      </p>

      <button type="submit">
        Создать бронирование
      </button>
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

input,
textarea {
  padding: 10px;
  border: 1px solid #aaa;
  border-radius: 5px;
  font-size: 15px;
}

button {
  padding: 12px;
  background: #1976d2;
  color: white;
  border: none;
  border-radius: 5px;
  cursor: pointer;
}

button:hover {
  background: #0d47a1;
}

.error {
  color: red;
  margin: 0 0 10px;
  font-size: 14px;
}
</style>
