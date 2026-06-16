<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import type { CabinetEquipmentResponse } from '../api/types'

const items = ref<CabinetEquipmentResponse[]>([])
const loading = ref(false)

async function load() {
  loading.value = true
  try {
    const { data } = await http.get<CabinetEquipmentResponse[]>('/cabinet/equipment')
    items.value = data
  } catch (e: any) {
    toast.fromError(e, 'Ошибка загрузки оборудования')
  } finally {
    loading.value = false
  }
}

onMounted(load)
</script>

<template>
  <div class="page">
    <h1>Моё оборудование</h1>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    <div v-else-if="items.length === 0" class="empty-state">
      <p>У вас пока нет оборудования</p>
    </div>
    
    <table v-else class="data-table">
      <thead>
        <tr>
          <th>Название</th>
          <th>Тип</th>
          <th>Серийный номер</th>
          <th>Моточасы</th>
          <th>Ресурс</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.name }}</td>
          <td>{{ item.type }}</td>
          <td>{{ item.serialNumber || '—' }}</td>
          <td>{{ item.currentOperatingHours ?? '—' }}</td>
          <td>{{ item.serviceLifeHours ?? '—' }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.page { padding: 1rem; }
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.empty-state { padding: 3rem; text-align: center; color: var(--color-text-secondary); }
</style>
