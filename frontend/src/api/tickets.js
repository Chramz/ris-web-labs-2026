import { getToken, getUser, logout, USE_MOCK } from '../services/auth'
import { mockGetTickets, mockCreateTicket, mockGetRooms, mockGetAssignees, mockAssign, mockChangeStatus, mockGetTicket } from './mockTickets'
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
async function request(path, options = {}) {
  const token = getToken()
  const headers = { 'Content-Type': 'application/json', ...options.headers }
  if (token) headers.Authorization = `Bearer ${token}`
  let response
  try { response = await fetch(`${baseUrl}${path}`, { ...options, headers }) }
  catch { throw new Error('Нет связи с сервером. Проверьте запуск API.') }
  if (response.status === 401) {
    logout()
    window.location.href = '/login'
    throw Object.assign(new Error('Требуется авторизация'), { status: 401 })
  }
  const data = await response.json().catch(() => null)
  if (!response.ok) {
    const validation = data?.errors && Object.values(data.errors).flat()[0]
    const fallback = {400:'Проверьте поля.',403:'Недостаточно прав.',404:'Запись не найдена.',409:'Конфликт расписания или статуса.',500:'Сервер не смог обработать запрос.'}
    throw Object.assign(new Error(data?.message || validation || data?.detail || fallback[response.status] || 'Ошибка запроса'), { status: response.status })
  }
  return data
}
const normalize = item => ({ ...item, siteId: item.hallId })
export async function getTickets() {
  const data = USE_MOCK ? await mockGetTickets(getUser()) : await request('/api/bookings')
  return data.map(normalize)
}
export async function getTicket(id) {
  return normalize(USE_MOCK ? await mockGetTicket(getUser(),id) : await request('/api/bookings/'+id))
}
export async function getRooms() {
  return USE_MOCK ? mockGetRooms(getUser()) : request('/api/bookings/rooms')
}
export async function createTicket(body) {
  const payload = { title: body.title, hallId: body.siteId, description: body.description,
    bookingDate: body.bookingDate, bookingTime: body.bookingTime.length===5 ? body.bookingTime+':00' : body.bookingTime }
  if (USE_MOCK) return normalize(await mockCreateTicket(getUser(),{...payload,force500:body.force500}))
  return normalize(await request('/api/bookings',{method:'POST',body:JSON.stringify(payload)}))
}
export async function getAssignees() {
  return USE_MOCK ? mockGetAssignees(getUser()) : request('/api/bookings/assignees')
}
export async function assignTicket(id, assigneeUserId) {
  return normalize(USE_MOCK ? await mockAssign(getUser(),id,assigneeUserId) :
    await request(`/api/bookings/${id}/assignee`,{method:'PATCH',body:JSON.stringify({assigneeUserId})}))
}
export async function changeTicketStatus(id,status) {
  return normalize(USE_MOCK ? await mockChangeStatus(getUser(),id,status) :
    await request(`/api/bookings/${id}/status`,{method:'PATCH',body:JSON.stringify({status})}))
}
