
import {
  mockGetTickets,
  mockCreateTicket
} from './mockTickets'

// true — используем mock
// false — используем настоящий fetch
const USE_MOCK = true

const baseUrl = import.meta.env.VITE_API_BASE_URL

function createError(result) {
  const error = new Error(
    result.data?.message || 'Ошибка запроса'
  )

  error.status = result.status

  return error
}

export async function getTickets() {
  if (USE_MOCK) {
    const result = await mockGetTickets()

    if (!result.ok) {
      throw createError(result)
    }

    return result.data
  }

  const response = await fetch(`${baseUrl}/api/tickets`)

  if (!response.ok) {
    const error = new Error('Ошибка загрузки списка')
    error.status = response.status
    throw error
  }

  return await response.json()
}

export async function createTicket(body) {
  if (USE_MOCK) {
    const result = await mockCreateTicket(body)

    if (!result.ok) {
      throw createError(result)
    }

    return result.data
  }

  const response = await fetch(`${baseUrl}/api/tickets`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(body)
  })

  if (!response.ok) {
    const error = new Error('Ошибка создания записи')
    error.status = response.status
    throw error
  }

  return await response.json()
}
