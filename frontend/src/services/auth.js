
const TOKEN_KEY = 'booking_token'
const USER_KEY = 'booking_user'

export function getToken() {
  return localStorage.getItem(TOKEN_KEY)
}

export function getUser() {
  const value = localStorage.getItem(USER_KEY)

  return value ? JSON.parse(value) : null
}

export function isAuthenticated() {
  return Boolean(getToken())
}

export async function login(name, password) {
  const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify({ name, password })
  })

  const data = await response.json()

  if (!response.ok) {
    const error = new Error(data.message || 'Неверный логин или пароль')
    error.status = response.status
    throw error
  }

  localStorage.setItem(TOKEN_KEY, data.token)
  localStorage.setItem(USER_KEY, JSON.stringify({
    name: data.name,
    role: data.role
  }))

  return data
}

export function logout() {
  localStorage.removeItem(TOKEN_KEY)
  localStorage.removeItem(USER_KEY)
}
