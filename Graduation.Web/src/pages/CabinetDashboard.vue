<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import type { CabinetEquipmentResponse, CabinetRequestResponse } from '../api/types'

const equipment = ref<CabinetEquipmentResponse[]>([])
const requests = ref<CabinetRequestResponse[]>([])
const loading = ref(false)

async function load() {
  loading.value = true
  const [eqResult, reqResult] = await Promise.allSettled([
    http.get<CabinetEquipmentResponse[]>('/cabinet/equipment'),
    http.get<CabinetRequestResponse[]>('/cabinet/requests'),
  ])
  if (eqResult.status === 'fulfilled') {
    equipment.value = eqResult.value.data
  } else {
    toast.error('Ошибка загрузки оборудования')
  }
  if (reqResult.status === 'fulfilled') {
    requests.value = reqResult.value.data
  } else {
    toast.error('Ошибка загрузки заявок')
  }
  loading.value = false
}

onMounted(load)
</script>

<template>
  <div class="page">
    <h1>Личный кабинет</h1>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    
    <template v-else>
      <div class="cards">
        <div class="card">
          <div class="card__value">{{ equipment.length }}</div>
          <div class="card__label">Единиц оборудования</div>
        </div>
        <div class="card">
          <div class="card__value">{{ requests.length }}</div>
          <div class="card__label">Заявок на ремонт</div>
        </div>
      </div>
      
      <h2>Моё оборудование</h2>
      <div v-if="equipment.length === 0" class="empty-state">
        <p>У вас пока нет оборудования</p>
      </div>
      <table v-else class="data-table">
        <thead>
          <tr>
            <th>Название</th>
            <th>Серийный номер</th>
            <th>Моточасы</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="item in equipment" :key="item.id">
            <td>{{ item.name }}</td>
            <td>{{ item.serialNumber || '—' }}</td>
            <td>{{ item.currentOperatingHours ?? '—' }}</td>
          </tr>
        </tbody>
      </table>
    </template>
  </div>
</template>

<style scoped>
.page { padding: 1rem; }
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.empty-state { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 1rem; margin-bottom: 2rem; }
.card { background: var(--color-surface); border-radius: 8px; padding: 1.5rem; text-align: center; border: 1px solid var(--color-border); }
.card__value { font-size: 2rem; font-weight: 700; color: var(--color-primary); }
.card__label { margin-top: 0.5rem; color: var(--color-text-secondary); }
</style>
