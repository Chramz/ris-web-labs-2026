
import { createRouter, createWebHistory } from 'vue-router'

import TicketList from './pages/TicketList.vue'
import TicketNew from './pages/TicketNew.vue'
import Login from './pages/Login.vue'
import { getUser, isAuthenticated } from './services/auth'

const routes = [
  {
    path: '/',
    component: TicketList,
    meta: { requiresAuth: true }
  },
  {
    path: '/new',
    component: TicketNew,
    meta: {
      requiresAuth: true,
      role: 'Teacher'
    }
  },
  {
    path: '/login',
    component: Login
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to) => {
  if (to.meta.requiresAuth && !isAuthenticated()) {
    return '/login'
  }

  if (to.meta.role) {
    const user = getUser()

    if (!user || user.role !== to.meta.role) {
      return '/'
    }
  }

  if (to.path === '/login' && isAuthenticated()) {
    return '/'
  }
})

export default router
