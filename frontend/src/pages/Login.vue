<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { Activity, ArrowRight, CalendarDays, CheckCircle2, Eye, EyeOff, KeyRound, UserRound } from 'lucide-vue-next'
import { login, USE_MOCK } from '../services/auth'
const router=useRouter(), loginName=ref(''), password=ref(''), errorMessage=ref(''), isLoading=ref(false), visible=ref(false)
async function signIn(){
  if(isLoading.value)return
  errorMessage.value='';isLoading.value=true
  try{await login(loginName.value,password.value);router.push('/')}
  catch(e){errorMessage.value=e.message||'Не удалось подключиться к серверу.'}
  finally{isLoading.value=false}
}
function selectDemo(name,pass){loginName.value=name;password.value=pass;errorMessage.value=''}
</script>
<template>
  <section class="login-hero">
    <div class="hero-brand"><span class="brand-icon"><Activity :size="28" :stroke-width="2.7"/></span><strong>точка<span class="brand-accent">спорта</span></strong></div>
    <div class="court-art" aria-hidden="true"><div class="court"><div class="court-circle"></div><div class="court-half"></div><div class="court-key left"></div><div class="court-key right"></div></div></div>
    <div class="hero-copy"><span class="hero-tag"><CalendarDays :size="16"/> Управление спортивным комплексом</span>
      <h1>Всё по<br>расписанию.</h1>
      <p>Один сервис для организации работы залов, назначения тренеров и контроля проведения занятий.</p>
      <div class="hero-features"><span><CheckCircle2 :size="18"/> Без накладок</span><span><CheckCircle2 :size="18"/> Единое расписание</span></div>
    </div>
    <div class="hero-bottom">СК «Точка спорта» · Внутренняя система</div>
  </section>
  <section class="login-area">
    <div class="login-form-wrap">
      <div class="login-kicker">РАБОЧИЙ КАБИНЕТ</div>
      <h2>Добро пожаловать</h2><p class="muted">Войдите под своей учётной записью.</p>
      <form class="login-form" @submit.prevent="signIn">
        <label for="login">Имя пользователя</label>
        <div class="input-icon"><UserRound :size="18"/><input id="login" v-model="loginName" placeholder="Фамилия Имя" required autocomplete="username" autofocus></div>
        <label for="password">Пароль</label>
        <div class="input-icon"><KeyRound :size="18"/><input id="password" v-model="password" :type="visible?'text':'password'" placeholder="Введите пароль" required autocomplete="current-password"><button type="button" class="icon-btn" :aria-label="visible?'Скрыть пароль':'Показать пароль'" @click="visible=!visible"><component :is="visible?EyeOff:Eye" :size="18"/></button></div>
        <div v-if="errorMessage" class="alert error" role="alert">{{errorMessage}}</div>
        <button class="btn primary login-submit" :disabled="isLoading" type="submit">{{isLoading?'Вход…':'Войти в кабинет'}} <ArrowRight :size="19"/></button>
      </form>
      <div v-if="USE_MOCK" class="demo-accounts"><p>Попробовать демо</p><div class="demo-buttons"><button class="btn secondary" @click="selectDemo('Иванов Иван','TeacherLab11!2026')">Администратор</button><button class="btn secondary" @click="selectDemo('Петров Пётр','RoomAdminLab11!2026')">Тренер</button></div><small>Демо-данные хранятся в памяти до перезагрузки.</small></div>
    </div>
    <small class="login-foot">Доступ для сотрудников спортивного комплекса</small>
  </section>
</template>
