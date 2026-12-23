
import { getToken, logout } from '../services/auth'

const baseUrl = 'http://127.0.0.1:5025'

async function request(path, options = {}) {
  const headers = {
    'Content-Type': 'application/json',
    ...options.headers
  }

  const token = getToken()

  if (token) {
    headers.Authorization = `Bearer ${token}`
  }

  const response = await fetch(`${baseUrl}${path}`, {
    ...options,
    headers
  })

  if (response.status === 401) {
    logout()
    window.location.href = '/login'
    throw Object.assign(new Error('Требуется авторизация'), {
      status: 401
    })
  }

  const data = response.status === 204
    ? null
    : await response.json().catch(() => null)

  if (!response.ok) {
    throw Object.assign(
      new Error(data?.message || 'Ошибка запроса'),
      { status: response.status }
    )
  }

  return data
}

export async function getTickets() {
  const data = await request('/api/bookings')

  return data.map(item => ({
    ...item,
    siteId: item.hallId
  }))
}

export async function createTicket(body) {
  const data = await request('/api/bookings', {
    method: 'POST',
    body: JSON.stringify({
      title: body.title,
      hallId: body.siteId,
      description: body.description
    })
  })

  return {
    ...data,
    siteId: data.hallId
  }
}
