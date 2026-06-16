<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import DataTable from '../components/DataTable.vue'
import { canEdit } from '../auth'
import type { MaintenanceKindResponse } from '../api/types'
import { MaintenanceKindCode } from '../api/types'
import { maintenanceKindCodeLabels, enumOptions } from '../api/enumLabels'

const codeOptions = enumOptions(maintenanceKindCodeLabels)

const columns = [
  { key: 'id', label: 'ID' },
  { key: 'code', label: 'Код', format: (v: unknown) => maintenanceKindCodeLabels[v as MaintenanceKindCode] ?? String(v) },
  { key: 'name', label: 'Название' },
  { key: 'intervalHours', label: 'Интервал (ч)' },
  { key: 'estimatedLaborHours', label: 'Трудоёмкость (чел-ч)' },
  { key: 'requiredCrewSize', label: 'Бригада (чел)' },
]

const rows = ref<MaintenanceKindResponse[]>([])
const showModal = ref(false)
const editingId = ref<number | null>(null)
const loading = ref(false)
const saving = ref(false)

const form = ref({
  code: MaintenanceKindCode.ShiftDaily as number,
  name: '',
  intervalHours: 0,
  estimatedLaborHours: 0,
  requiredCrewSize: 1,
})
const errors = ref<Record<string, string>>({})

async function load() {
  loading.value = true
  try {
    const { data } = await http.get<MaintenanceKindResponse[]>('/maintenancekinds')
    rows.value = data
  } catch {
    toast.error('Ошибка загрузки')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  errors.value = {}
  form.value = { code: MaintenanceKindCode.ShiftDaily, name: '', intervalHours: 0, estimatedLaborHours: 0, requiredCrewSize: 1 }
  showModal.value = true
}

function openEdit(row: Record<string, unknown>) {
  const k = row as unknown as MaintenanceKindResponse
  editingId.value = k.id
  errors.value = {}
  form.value = { code: k.code, name: k.name, intervalHours: k.intervalHours, estimatedLaborHours: k.estimatedLaborHours, requiredCrewSize: k.requiredCrewSize }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (!form.value.name.trim()) errors.value.name = 'Введите название'
  if (form.value.intervalHours < 0) errors.value.intervalHours = 'Интервал не может быть отрицательным'
  if (form.value.estimatedLaborHours <= 0) errors.value.estimatedLaborHours = 'Трудоёмкость должна быть > 0'
  if (form.value.requiredCrewSize <= 0) errors.value.requiredCrewSize = 'Бригада должна быть > 0'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    if (editingId.value) {
      await http.put(`/maintenancekinds/${editingId.value}`, form.value)
      toast.success('Вид ТО обновлён')
    } else {
      await http.post('/maintenancekinds', form.value)
      toast.success('Вид ТО создан')
    }
    showModal.value = false
    await load()
  } catch (e: any) {
    toast.fromError(e, 'Ошибка сохранения')
  } finally {
    saving.value = false
  }
}

async function remove(row: Record<string, unknown>) {
  if (!confirm('Удалить вид ТО?')) return
  try {
    await http.delete(`/maintenancekinds/${row.id}`)
    toast.success('Вид ТО удалён')
    await load()
  } catch {
    toast.error('Ошибка удаления')
  }
}

onMounted(load)
</script>

<template>
  <div>
    <div class="page-header">
      <h1>Виды ТО</h1>
      <button v-if="canEdit()" class="btn btn--primary" @click="openCreate">Добавить</button>
    </div>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    <DataTable v-else :columns="columns" :rows="rows">
      <template v-if="canEdit()" #actions="{ row }">
        <button class="btn btn--sm btn--primary" @click="openEdit(row)">Изм.</button>
        <button class="btn btn--sm btn--danger" @click="remove(row)">Удл.</button>
      </template>
    </DataTable>
    
    <Modal
      v-if="showModal"
      :title="editingId ? 'Редактировать вид ТО' : 'Новый вид ТО'"
      @close="showModal = false"
    >
      <form class="form" @submit.prevent="save">
        <div class="form__field">
          <label>Код</label>
          <select v-model.number="form.code">
            <option v-for="opt in codeOptions" :key="opt.value" :value="opt.value">{{ opt.label }}</option>
          </select>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.name }">
          <label class="form__field-required">Название</label>
          <input v-model="form.name" />
          <span v-if="errors.name" class="form__field-error">{{ errors.name }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.intervalHours }">
          <label class="form__field-required">Интервал (моточасы)</label>
          <input v-model.number="form.intervalHours" type="number" min="0" />
          <span v-if="errors.intervalHours" class="form__field-error">{{ errors.intervalHours }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.estimatedLaborHours }">
          <label class="form__field-required">Трудоёмкость (чел-ч)</label>
          <input v-model.number="form.estimatedLaborHours" type="number" min="0.01" step="0.01" />
          <span v-if="errors.estimatedLaborHours" class="form__field-error">{{ errors.estimatedLaborHours }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.requiredCrewSize }">
          <label class="form__field-required">Бригада (чел)</label>
          <input v-model.number="form.requiredCrewSize" type="number" min="1" />
          <span v-if="errors.requiredCrewSize" class="form__field-error">{{ errors.requiredCrewSize }}</span>
        </div>
      </form>
      
      <template #footer>
        <button class="btn btn--secondary" @click="showModal = false">Отмена</button>
        <button class="btn btn--primary" :disabled="saving" @click="save">
          {{ saving ? 'Сохранение...' : (editingId ? 'Сохранить' : 'Создать') }}
        </button>
      </template>
    </Modal>
  </div>
</template>

<style scoped>
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.form { max-width: 100%; margin: 0; border: none; padding: 0; background: transparent; }
</style>
