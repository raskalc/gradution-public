<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import type { DashboardSummaryResponse, OperatingHoursResponse, BreakdownFrequencyResponse, MaintenanceTimelineResponse } from '../api/types'

const summary = ref<DashboardSummaryResponse>({ totalMachines: 0, activeMaintenance: 0, openRepairs: 0, totalSales: 0 })
const operatingHours = ref<OperatingHoursResponse[]>([])
const breakdownFrequency = ref<BreakdownFrequencyResponse[]>([])
const timeline = ref<MaintenanceTimelineResponse[]>([])
const loading = ref(false)

async function load() {
  loading.value = true
  try {
    const [s, oh, bf, tl] = await Promise.all([
      http.get<DashboardSummaryResponse>('/dashboard/summary'),
      http.get<OperatingHoursResponse[]>('/dashboard/operating-hours'),
      http.get<BreakdownFrequencyResponse[]>('/dashboard/breakdown-frequency'),
      http.get<MaintenanceTimelineResponse[]>('/dashboard/maintenance-timeline'),
    ])
    summary.value = s.data
    operatingHours.value = oh.data
    breakdownFrequency.value = bf.data
    timeline.value = tl.data
  } catch {
    toast.error('Ошибка загрузки дашборда')
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<template>
  <div class="dashboard">
    <h1>Панель управления</h1>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    
    <template v-else>
      <div class="cards">
        <div class="card">
          <div class="card__value">{{ summary.totalMachines }}</div>
          <div class="card__label">Станков</div>
        </div>
        <div class="card">
          <div class="card__value">{{ summary.activeMaintenance }}</div>
          <div class="card__label">Активных ТО</div>
        </div>
        <div class="card">
          <div class="card__value">{{ summary.openRepairs }}</div>
          <div class="card__label">Открытых заявок</div>
        </div>
        <div class="card">
          <div class="card__value">{{ summary.totalSales }}</div>
          <div class="card__label">Продаж</div>
        </div>
      </div>
      
      <div class="section">
        <h2>Моточасы оборудования</h2>
        <div v-if="operatingHours.length === 0" class="empty">Нет данных</div>
        <table v-else class="data-table">
          <thead>
            <tr>
              <th>Название</th>
              <th>Серийный номер</th>
              <th>Текущие моточасы</th>
              <th>Ресурс</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in operatingHours" :key="item.serialNumber || item.name">
              <td>{{ item.name }}</td>
              <td>{{ item.serialNumber }}</td>
              <td>{{ item.currentOperatingHours }}</td>
              <td>{{ item.serviceLifeHours }}</td>
            </tr>
          </tbody>
        </table>
      </div>
      
      <div class="section">
        <h2>Частота поломок по категориям</h2>
        <div v-if="breakdownFrequency.length === 0" class="empty">Нет данных</div>
        <table v-else class="data-table">
          <thead>
            <tr>
              <th>Категория</th>
              <th>Количество</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in breakdownFrequency" :key="item.category">
              <td>{{ item.category }}</td>
              <td>{{ item.count }}</td>
            </tr>
          </tbody>
        </table>
      </div>
      
      <div class="section">
        <h2>График выполнения ТО (последние 6 мес.)</h2>
        <div v-if="timeline.length === 0" class="empty">Нет данных</div>
        <table v-else class="data-table">
          <thead>
            <tr>
              <th>Месяц</th>
              <th>Количество</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="item in timeline" :key="`${item.year}-${item.month}`">
              <td>{{ item.month }}.{{ item.year }}</td>
              <td>{{ item.count }}</td>
            </tr>
          </tbody>
        </table>
      </div>
    </template>
  </div>
</template>

<style scoped>
.dashboard { padding: 1rem; }
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.empty { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(180px, 1fr)); gap: 1rem; margin-bottom: 2rem; }
.card { background: var(--color-surface); border-radius: 8px; padding: 1.5rem; text-align: center; border: 1px solid var(--color-border); }
.card__value { font-size: 2rem; font-weight: 700; color: var(--color-primary); }
.card__label { margin-top: 0.5rem; color: var(--color-text-secondary); }
.section { margin-bottom: 2rem; }
</style>
