<script setup>
import { computed } from 'vue'
import { STATUSES } from '../utils/schedule'
const props=defineProps({status:String})
const statusInfo=computed(()=>STATUSES[props.status]||{label:props.status,css:'cancelled'})
</script>
<template><span class="status-badge" :class="statusInfo.css"><i/>{{statusInfo.label}}</span></template>
