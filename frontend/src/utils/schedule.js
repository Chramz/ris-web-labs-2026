export const ROLES = { coordinator: 'Teacher', coach: 'RoomAdmin' }
export const roleName = role => role === ROLES.coordinator ? 'Администратор' : 'Тренер'
export const STATUSES = {
  New: { label: 'Запланировано', css: 'planned' },
  InProgress: { label: 'В процессе', css: 'active' },
  Closed: { label: 'Завершено', css: 'done' },
  Cancelled: { label: 'Отменено', css: 'cancelled' },
}
export const hours = Array.from({ length: 14 }, (_, i) => String(i + 8).padStart(2, '0') + ':00')
export function dateKey(date = new Date()) {
  return [date.getFullYear(), String(date.getMonth()+1).padStart(2,'0'), String(date.getDate()).padStart(2,'0')].join('-')
}
export function localDate(key) {
  const [y,m,d] = key.split('-').map(Number)
  return new Date(y,m-1,d)
}
export function shiftDate(key, amount) {
  const date = localDate(key)
  date.setDate(date.getDate() + amount)
  return dateKey(date)
}
export function dateLabel(key, options={ day: 'numeric', month: 'long', year: 'numeric' }) {
  return localDate(key).toLocaleDateString('ru-RU', options)
}
export const timeLabel = v => v?.slice(0,5) || '—'
export function timeRange(value) {
  const start = timeLabel(value)
  if (start === '—') return start
  const [h,m] = start.split(':').map(Number)
  return start + '–' + String((h+1)%24).padStart(2,'0') + ':' + String(m).padStart(2,'0')
}
export const initials = name => (name || '').split(' ').filter(Boolean).slice(0,2).map(s => s[0]).join('').toUpperCase()
export const shortName = name => name ? name.split(' ').map((v,i)=>i===1?v[0]+'.':v).join(' ') : 'Не назначен'
export function roomTheme(room) {
  const name = room.name || room.hallName || ''
  if (name.includes('Тренаж')) return { icon: 'dumbbell', color: 'violet', description: 'Силовые и функциональные занятия' }
  if (name.includes('групповых')) return { icon: 'activity', color: 'amber', description: 'Гимнастика, растяжка и групповые занятия' }
  if (name.includes('единоборств')) return { icon: 'shield', color: 'blue', description: 'Техника, координация и спортивная подготовка' }
  return { icon: 'ball', color: 'green', description: 'Волейбол, баскетбол и командные игры' }
}
export function overlaps(a, b) {
  const mins = v => { const [h,m] = v.split(':').map(Number); return h*60+m }
  return Math.abs(mins(a)-mins(b)) < 60
}

export function sessionCount(n) {
  const r=n%100, last=n%10
  return n+' '+(r>=11&&r<=14?'занятий':last===1?'занятие':last>=2&&last<=4?'занятия':'занятий')
}
