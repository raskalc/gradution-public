<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import type { AlertResponse } from '../api/types'

const alerts = ref<AlertResponse[]>([])
const loading = ref(false)

async function load() {
  loading.value = true
  try {
    const { data } = await http.get<AlertResponse[]>('/alerts')
    alerts.value = data
  } catch {
    toast.error('Ошибка загрузки предупреждений')
  } finally {
    loading.value = false
  }
}

function severityClass(alert: AlertResponse): string {
  if (alert.hoursRemaining <= 25) return 'alert-row--critical'
  return 'alert-row--warning'
}

onMounted(load)
</script>

<template>
  <div class="page">
    <h1>Предупреждения о предстоящих ТО</h1>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    <p v-else-if="alerts.length === 0" class="no-alerts">Нет предупреждений</p>
    
    <table v-else class="data-table">
      <thead>
        <tr>
          <th>Станок</th>
          <th>Серийный номер</th>
          <th>Вид ТО</th>
          <th>Текущие моточасы</th>
          <th>Следующее ТО при</th>
          <th>Осталось часов</th>
        </tr>
      </thead>
      <tbody>
        <tr
          v-for="a in alerts"
          :key="`${a.nomenclatureId}-${a.maintenanceKindName}`"
          :class="severityClass(a)"
        >
          <td>{{ a.name }}</td>
          <td>{{ a.serialNumber }}</td>
          <td>{{ a.maintenanceKindName }}</td>
          <td>{{ a.currentOperatingHours }}</td>
          <td>{{ a.nextDueAtHours }}</td>
          <td><strong>{{ a.hoursRemaining }}</strong></td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.page { padding: 1rem; }
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.no-alerts { color: var(--color-text-secondary); padding: 32px; text-align: center; }
.alert-row--critical { background: rgba(211, 47, 47, 0.08); }
.alert-row--warning { background: rgba(249, 168, 37, 0.08); }
</style>
