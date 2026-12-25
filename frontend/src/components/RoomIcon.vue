<script setup>
import { computed } from 'vue'
import { Dumbbell, Activity, Shield, Volleyball } from 'lucide-vue-next'
import { roomTheme } from '../utils/schedule'
const props=defineProps({room:{type:Object,required:true},small:Boolean})
const theme=computed(()=>roomTheme(props.room))
const icons={dumbbell:Dumbbell,activity:Activity,shield:Shield,ball:Volleyball}
</script>
<template><span class="room-icon" :class="[theme.color,{small}]"><component :is="icons[theme.icon]" :size="small?17:23" :stroke-width="1.8"/></span></template>
