
<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { addTicket } from '../ticketsStore'
import { createTicket } from '../api/tickets'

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

const isSubmitting = ref(false)
const submitError = ref('')

async function onCreate() {
  if (isSubmitting.value) return

  errors.value = {
    title: '',
    siteId: '',
    description: ''
  }

  submitError.value = ''

  const title = form.value.title.trim()
  const siteId = form.value.siteId
  const description = form.value.description.trim()

  if (title.length < 5 || title.length > 80) {
    errors.value.title =
      'Название должно содержать от 5 до 80 символов'
  }

  if (!Number.isInteger(siteId) || siteId <= 0) {
    errors.value.siteId =
      'ID зала должен быть целым числом больше нуля'
  }

  if (description.length < 10 || description.length > 500) {
    errors.value.description =
      'Описание должно содержать от 10 до 500 символов'
  }

  if (
    errors.value.title ||
    errors.value.siteId ||
    errors.value.description
  ) {
    return
  }

  isSubmitting.value = true

  try {
    const createdTicket = await createTicket({
      title,
      siteId,
      description
    })

    addTicket(createdTicket)

    form.value = {
      title: '',
      siteId: 1,
      description: ''
    }

    router.push('/')
  } catch (error) {
    if (error.status === 400) {
      submitError.value = 'Проверьте поля. Сервер отклонил данные.'
    } else if (error.status === 500) {
      submitError.value =
        'Сервер не смог обработать запрос. Попробуйте позже.'
    } else {
      submitError.value =
        'Нет связи с сервером. Проверьте подключение.'
    }
  } finally {
    isSubmitting.value = false
  }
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

      <p v-if="submitError" class="error">
        {{ submitError }}
      </p>

      <button type="submit" :disabled="isSubmitting">
        {{ isSubmitting ? 'Создаём...' : 'Создать бронирование' }}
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

button:disabled {
  background: #999;
  cursor: not-allowed;
}

.error {
  color: red;
  margin: 0;
  font-size: 14px;
}
</style>
