<script setup>
import { useRouter } from 'vue-router'
import { CalendarDays, LayoutGrid, LogOut, Plus, Activity, Building2 } from 'lucide-vue-next'
import { currentUser, logout, USE_MOCK } from '../services/auth'
import { initials, roleName, ROLES } from '../utils/schedule'
const router=useRouter()
function signOut(){ logout(); router.push('/login') }
</script>

<template>
  <aside class="sidebar">
    <router-link to="/" class="brand">
      <span class="brand-icon"><Activity :size="26" :stroke-width="2.7"/></span>
      <span>точка<span class="brand-accent">спорта</span><small>Управление комплексом</small></span>
    </router-link>
    <div class="sidebar-main">
      <p class="nav-caption">РАБОЧЕЕ ПРОСТРАНСТВО</p>
      <nav class="side-nav">
        <router-link to="/" exact-active-class="nav-active"><CalendarDays :size="20"/><span>{{currentUser?.role===ROLES.coordinator?'Расписание':'Мои тренировки'}}</span></router-link>
        <router-link to="/rooms" active-class="nav-active"><LayoutGrid :size="20"/><span>Спортивные залы</span></router-link>
        <router-link v-if="currentUser?.role===ROLES.coordinator" to="/new" active-class="nav-active"><Plus :size="20"/><span>Создать занятие</span></router-link>
      </nav>
      <div class="sidebar-space"/>
      <div class="complex-info"><Building2 :size="19"/><div><strong>СК «Точка спорта»</strong><small>08:00 – 22:00 ежедневно</small></div></div>
      <div class="account">
        <div class="avatar dark">{{initials(currentUser?.name)}}</div>
        <div class="account-name"><strong>{{currentUser?.name}}</strong><small>{{roleName(currentUser?.role)}}</small></div>
        <button class="icon-btn logout" type="button" title="Выйти" aria-label="Выйти" @click="signOut"><LogOut :size="18"/></button>
      </div>
      <small v-if="USE_MOCK" class="demo-label">Демонстрационный режим</small>
    </div>
  </aside>
</template>
