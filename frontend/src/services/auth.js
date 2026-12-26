import { shallowRef } from 'vue'
import { mockLogin } from '../api/mockTickets'
const TOKEN_KEY = 'booking_token'
const USER_KEY = 'booking_user'
export const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'
function restoreUser() {
  try {
    const data = JSON.parse(localStorage.getItem(USER_KEY) || 'null')
    return data?.mock === USE_MOCK && data?.id ? data : null
  } catch { return null }
}
export const currentUser = shallowRef(restoreUser())
export function getToken() { return currentUser.value ? localStorage.getItem(TOKEN_KEY) : null }
export function getUser() { return currentUser.value }
export function isAuthenticated() { return Boolean(getToken()) }
export async function login(name, password) {
  const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
  let data
  if (USE_MOCK) data = await mockLogin(name, password)
  else {
    let response
    try {
      response = await fetch(`${baseUrl}/api/auth/login`, {
        method: 'POST', headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ login: name.trim(), password })
      })
    } catch { throw new Error('Нет связи с сервером') }
    data = await response.json().catch(() => null)
    if (!response.ok) throw Object.assign(new Error(data?.message || 'Не удалось войти'), { status: response.status })
  }
  const user = { id: data.id, name: data.name, role: data.role, mock: USE_MOCK }
  localStorage.setItem(TOKEN_KEY, data.token)
  localStorage.setItem(USER_KEY, JSON.stringify(user))
  currentUser.value = user
  return data
}
export function logout() {
  localStorage.removeItem(TOKEN_KEY)
  localStorage.removeItem(USER_KEY)
  currentUser.value = null
}
