<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import type { CabinetEquipmentResponse, CabinetRequestResponse } from '../api/types'

const items = ref<CabinetRequestResponse[]>([])
const equipment = ref<CabinetEquipmentResponse[]>([])
const showModal = ref(false)
const loading = ref(false)
const saving = ref(false)

const form = ref({
  nomenclatureId: null as number | null,
  description: '',
  category: 1,
  severity: 1,
  operatingHoursAtFailure: 0,
})

const errors = ref<Record<string, string>>({})

async function load() {
  loading.value = true
  try {
    const { data } = await http.get<CabinetRequestResponse[]>('/cabinet/requests')
    items.value = data
  } catch (e: any) {
    toast.error('Ошибка загрузки заявок')
  } finally {
    loading.value = false
  }
}

async function loadEquipment() {
  try {
    const { data } = await http.get<CabinetEquipmentResponse[]>('/cabinet/equipment')
    equipment.value = data
  } catch {
    // silently fail, equipment is for dropdown
  }
}

function openModal() {
  errors.value = {}
  form.value = { nomenclatureId: null, description: '', category: 1, severity: 1, operatingHoursAtFailure: 0 }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (!form.value.nomenclatureId) errors.value.nomenclatureId = 'Выберите оборудование'
  if (!form.value.description.trim()) errors.value.description = 'Введите описание проблемы'
  if (form.value.operatingHoursAtFailure < 0) errors.value.operatingHoursAtFailure = 'Некорректное значение'
  return Object.keys(errors.value).length === 0
}

async function submit() {
  if (!validate()) return
  saving.value = true
  try {
    await http.post('/cabinet/requests', form.value)
    showModal.value = false
    toast.success('Заявка создана')
    await load()
  } catch (e: any) {
    toast.fromError(e, 'Ошибка создания заявки')
  } finally {
    saving.value = false
  }
}

onMounted(() => { load(); loadEquipment() })
</script>

<template>
  <div class="page">
    <div class="page-header">
      <h1>Мои заявки</h1>
      <button class="btn btn--primary" @click="openModal">Новая заявка</button>
    </div>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    <div v-else-if="items.length === 0" class="empty-state">
      <p>У вас пока нет заявок</p>
    </div>
    
    <table v-else class="data-table">
      <thead>
        <tr>
          <th>Дата</th>
          <th>Описание</th>
          <th>Статус</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ new Date(item.reportedAt).toLocaleDateString() }}</td>
          <td>{{ item.failureDescription }}</td>
          <td>
            <span class="status-badge" :class="`status--${item.status.toLowerCase()}`">
              {{ item.status }}
            </span>
          </td>
        </tr>
      </tbody>
    </table>
    
    <Modal v-if="showModal" title="Новая заявка" @close="showModal = false">
      <form class="form" @submit.prevent="submit">
        <div class="form__field" :class="{ 'form__field--error': errors.nomenclatureId }">
          <label class="form__field-required">Оборудование</label>
          <select v-model.number="form.nomenclatureId">
            <option :value="null" disabled>-- выберите --</option>
            <option v-for="e in equipment" :key="e.id" :value="e.id">
              {{ e.name }} ({{ e.serialNumber || '' }})
            </option>
          </select>
          <span v-if="errors.nomenclatureId" class="form__field-error">{{ errors.nomenclatureId }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.description }">
          <label class="form__field-required">Описание проблемы</label>
          <textarea v-model="form.description" rows="3"></textarea>
          <span v-if="errors.description" class="form__field-error">{{ errors.description }}</span>
        </div>
        
        <div class="form__field">
          <label>Категория</label>
          <select v-model.number="form.category">
            <option :value="1">Механика</option>
            <option :value="2">Электрика</option>
            <option :value="3">Гидравлика</option>
            <option :value="4">Пневматика</option>
            <option :value="5">ПО</option>
            <option :value="99">Другое</option>
          </select>
        </div>
        
        <div class="form__field">
          <label>Серьёзность</label>
          <select v-model.number="form.severity">
            <option :value="1">Незначительная</option>
            <option :value="2">Серьёзная</option>
            <option :value="3">Критическая</option>
          </select>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.operatingHoursAtFailure }">
          <label>Моточасы</label>
          <input v-model.number="form.operatingHoursAtFailure" type="number" min="0" />
          <span v-if="errors.operatingHoursAtFailure" class="form__field-error">{{ errors.operatingHoursAtFailure }}</span>
        </div>
      </form>
      
      <template #footer>
        <button class="btn btn--secondary" @click="showModal = false">Отмена</button>
        <button class="btn btn--primary" :disabled="saving" @click="submit">
          {{ saving ? 'Создание...' : 'Создать' }}
        </button>
      </template>
    </Modal>
  </div>
</template>

<style scoped>
.page { padding: 1rem; }
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.empty-state { padding: 3rem; text-align: center; color: var(--color-text-secondary); }

.status-badge {
  display: inline-block;
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 0.8rem;
  font-weight: 500;
  background: var(--color-bg);
  color: var(--color-text-secondary);
}

.status--reported { background: #fff3e0; color: #e65100; }
.status--diagnosed { background: #e3f2fd; color: #1565c0; }
.status--inprogress { background: #f3e5f5; color: #6a1b9a; }
.status--completed { background: #e8f5e9; color: #2e7d32; }
.status--deferred { background: #eceff1; color: #546e7a; }

.form { max-width: 100%; margin: 0; border: none; padding: 0; background: transparent; }
</style>
