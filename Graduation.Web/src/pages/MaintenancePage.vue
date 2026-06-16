<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import DataTable from '../components/DataTable.vue'
import { canEdit } from '../auth'
import type { ScheduledMaintenanceResponse, NomenclatureResponse, MaintenanceKindResponse } from '../api/types'
import { maintenanceStatusLabels } from '../api/enumLabels'
import { MaintenanceStatus } from '../api/types'

const nomenclatures = ref<NomenclatureResponse[]>([])
const kinds = ref<MaintenanceKindResponse[]>([])
const rows = ref<ScheduledMaintenanceResponse[]>([])
const showModal = ref(false)
const editingId = ref<number | null>(null)
const loading = ref(false)
const saving = ref(false)

const form = ref({ nomenclatureId: 0, maintenanceKindId: 0, scheduledAtOperatingHours: 0, scheduledDate: '', notes: '' })
const errors = ref<Record<string, string>>({})

const nomenclatureMap = ref<Record<number, string>>({})
const kindMap = ref<Record<number, string>>({})

const columns = [
  { key: 'id', label: 'ID' },
  { key: 'nomenclatureId', label: 'Станок', format: (v: unknown) => nomenclatureMap.value[v as number] ?? String(v) },
  { key: 'maintenanceKindId', label: 'Вид ТО', format: (v: unknown) => kindMap.value[v as number] ?? String(v) },
  { key: 'scheduledAtOperatingHours', label: 'При моточасах' },
  { key: 'scheduledDate', label: 'Плановая дата', format: (v: unknown) => v ? new Date(v as string).toLocaleDateString('ru') : '' },
  { key: 'status', label: 'Статус', format: (v: unknown) => maintenanceStatusLabels[v as MaintenanceStatus] ?? String(v) },
  { key: 'notes', label: 'Примечание' },
]

async function load() {
  loading.value = true
  try {
    const [mRes, kRes, sRes] = await Promise.all([
      http.get<NomenclatureResponse[]>('/nomenclature', { params: { type: 1 } }),
      http.get<MaintenanceKindResponse[]>('/maintenancekinds'),
      http.get<ScheduledMaintenanceResponse[]>('/scheduledmaintenances'),
    ])
    nomenclatures.value = mRes.data
    kinds.value = kRes.data
    rows.value = sRes.data
    nomenclatureMap.value = Object.fromEntries(mRes.data.map((n) => [n.id, `${n.name} (${n.serialNumber ?? ''})`]))
    kindMap.value = Object.fromEntries(kRes.data.map((k) => [k.id, k.name]))
  } catch {
    toast.error('Ошибка загрузки')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  errors.value = {}
  form.value = { nomenclatureId: 0, maintenanceKindId: 0, scheduledAtOperatingHours: 0, scheduledDate: '', notes: '' }
  showModal.value = true
}

function openEdit(row: Record<string, unknown>) {
  const s = row as unknown as ScheduledMaintenanceResponse
  editingId.value = s.id
  errors.value = {}
  form.value = {
    nomenclatureId: s.nomenclatureId,
    maintenanceKindId: s.maintenanceKindId,
    scheduledAtOperatingHours: s.scheduledAtOperatingHours,
    scheduledDate: s.scheduledDate ? new Date(s.scheduledDate).toISOString().slice(0, 16) : '',
    notes: s.notes ?? '',
  }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (form.value.nomenclatureId <= 0) errors.value.nomenclatureId = 'Выберите станок'
  if (form.value.maintenanceKindId <= 0) errors.value.maintenanceKindId = 'Выберите вид ТО'
  if (form.value.scheduledAtOperatingHours < 0) errors.value.scheduledAtOperatingHours = 'Некорректное значение'
  if (!form.value.scheduledDate) errors.value.scheduledDate = 'Выберите дату'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    const body = { ...form.value, scheduledDate: new Date(form.value.scheduledDate).toISOString() }
    if (editingId.value) {
      await http.put(`/scheduledmaintenances/${editingId.value}`, body)
      toast.success('ТО обновлено')
    } else {
      await http.post('/scheduledmaintenances', body)
      toast.success('ТО создано')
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
  if (!confirm('Удалить плановое ТО?')) return
  try {
    await http.delete(`/scheduledmaintenances/${row.id}`)
    toast.success('ТО удалено')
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
      <h1>Плановое ТО</h1>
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
      :title="editingId ? 'Редактировать ТО' : 'Новое плановое ТО'"
      @close="showModal = false"
    >
      <form class="form" @submit.prevent="save">
        <div class="form__field" :class="{ 'form__field--error': errors.nomenclatureId }">
          <label class="form__field-required">Станок</label>
          <select v-model.number="form.nomenclatureId">
            <option :value="0" disabled>-- выберите --</option>
            <option v-for="n in nomenclatures" :key="n.id" :value="n.id">{{ n.name }} ({{ n.serialNumber ?? '' }})</option>
          </select>
          <span v-if="errors.nomenclatureId" class="form__field-error">{{ errors.nomenclatureId }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.maintenanceKindId }">
          <label class="form__field-required">Вид ТО</label>
          <select v-model.number="form.maintenanceKindId">
            <option :value="0" disabled>-- выберите --</option>
            <option v-for="k in kinds" :key="k.id" :value="k.id">{{ k.name }}</option>
          </select>
          <span v-if="errors.maintenanceKindId" class="form__field-error">{{ errors.maintenanceKindId }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.scheduledAtOperatingHours }">
          <label class="form__field-required">При моточасах</label>
          <input v-model.number="form.scheduledAtOperatingHours" type="number" min="0" />
          <span v-if="errors.scheduledAtOperatingHours" class="form__field-error">{{ errors.scheduledAtOperatingHours }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.scheduledDate }">
          <label class="form__field-required">Плановая дата</label>
          <input v-model="form.scheduledDate" type="datetime-local" />
          <span v-if="errors.scheduledDate" class="form__field-error">{{ errors.scheduledDate }}</span>
        </div>
        
        <div class="form__field">
          <label>Примечание</label>
          <textarea v-model="form.notes" rows="2" />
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
