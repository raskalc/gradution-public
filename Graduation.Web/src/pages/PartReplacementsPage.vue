<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import DataTable from '../components/DataTable.vue'
import { canEdit } from '../auth'
import type { PartReplacementResponse, NomenclatureResponse, ScheduledMaintenanceResponse, UnplannedRepairResponse } from '../api/types'

const parts = ref<NomenclatureResponse[]>([])
const scheduledList = ref<ScheduledMaintenanceResponse[]>([])
const repairsList = ref<UnplannedRepairResponse[]>([])
const rows = ref<PartReplacementResponse[]>([])
const showModal = ref(false)
const editingId = ref<number | null>(null)
const loading = ref(false)
const saving = ref(false)

const partMap = ref<Record<number, string>>({})

const form = ref({
  nomenclatureId: 0, quantity: 1, replacedAt: '',
  scheduledMaintenanceId: null as number | null, unplannedRepairId: null as number | null,
})
const errors = ref<Record<string, string>>({})

const columns = [
  { key: 'id', label: 'ID' },
  { key: 'nomenclatureId', label: 'Запчасть', format: (v: unknown) => partMap.value[v as number] ?? String(v) },
  { key: 'quantity', label: 'Кол-во' },
  { key: 'replacedAt', label: 'Дата замены', format: (v: unknown) => v ? new Date(v as string).toLocaleString('ru') : '' },
  { key: 'scheduledMaintenanceId', label: 'Плановое ТО' },
  { key: 'unplannedRepairId', label: 'Внепл. ремонт' },
]

async function load() {
  loading.value = true
  try {
    const [partsRes, consumablesRes, sRes, rRes, prRes] = await Promise.all([
      http.get<NomenclatureResponse[]>('/nomenclature?type=3'),
      http.get<NomenclatureResponse[]>('/nomenclature?type=4'),
      http.get<ScheduledMaintenanceResponse[]>('/scheduledmaintenances'),
      http.get<UnplannedRepairResponse[]>('/unplannedrepairs'),
      http.get<PartReplacementResponse[]>('/partreplacements'),
    ])
    parts.value = [...partsRes.data, ...consumablesRes.data]
    scheduledList.value = sRes.data
    repairsList.value = rRes.data
    rows.value = prRes.data
    partMap.value = Object.fromEntries(parts.value.map((n) => [n.id, n.name]))
  } catch {
    toast.error('Ошибка загрузки')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  errors.value = {}
  form.value = { nomenclatureId: 0, quantity: 1, replacedAt: new Date().toISOString().slice(0, 16), scheduledMaintenanceId: null, unplannedRepairId: null }
  showModal.value = true
}

function openEdit(row: Record<string, unknown>) {
  const pr = row as unknown as PartReplacementResponse
  editingId.value = pr.id
  errors.value = {}
  form.value = {
    nomenclatureId: pr.nomenclatureId, quantity: pr.quantity,
    replacedAt: pr.replacedAt ? new Date(pr.replacedAt).toISOString().slice(0, 16) : '',
    scheduledMaintenanceId: pr.scheduledMaintenanceId, unplannedRepairId: pr.unplannedRepairId,
  }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (form.value.nomenclatureId <= 0) errors.value.nomenclatureId = 'Выберите запчасть'
  if (form.value.quantity <= 0) errors.value.quantity = 'Количество должно быть > 0'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    const body = { ...form.value, replacedAt: new Date(form.value.replacedAt).toISOString() }
    if (editingId.value) {
      await http.put(`/partreplacements/${editingId.value}`, body)
      toast.success('Замена обновлена')
    } else {
      await http.post('/partreplacements', body)
      toast.success('Замена создана')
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
  if (!confirm('Удалить запись о замене?')) return
  try {
    await http.delete(`/partreplacements/${row.id}`)
    toast.success('Замена удалена')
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
      <h1>Замены деталей</h1>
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
      :title="editingId ? 'Редактировать замену' : 'Новая замена'"
      @close="showModal = false"
    >
      <form class="form" @submit.prevent="save">
        <div class="form__field" :class="{ 'form__field--error': errors.nomenclatureId }">
          <label class="form__field-required">Запчасть</label>
          <select v-model.number="form.nomenclatureId">
            <option :value="0" disabled>-- выберите --</option>
            <option v-for="p in parts" :key="p.id" :value="p.id">{{ p.name }}</option>
          </select>
          <span v-if="errors.nomenclatureId" class="form__field-error">{{ errors.nomenclatureId }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.quantity }">
          <label class="form__field-required">Количество</label>
          <input v-model.number="form.quantity" type="number" min="0.001" step="0.001" />
          <span v-if="errors.quantity" class="form__field-error">{{ errors.quantity }}</span>
        </div>
        
        <div class="form__field">
          <label>Дата замены</label>
          <input v-model="form.replacedAt" type="datetime-local" />
        </div>
        
        <div class="form__field">
          <label>Плановое ТО</label>
          <select v-model="form.scheduledMaintenanceId">
            <option :value="null">-- нет --</option>
            <option v-for="s in scheduledList" :key="s.id" :value="s.id">#{{ s.id }}</option>
          </select>
        </div>
        
        <div class="form__field">
          <label>Внеплановый ремонт</label>
          <select v-model="form.unplannedRepairId">
            <option :value="null">-- нет --</option>
            <option v-for="r in repairsList" :key="r.id" :value="r.id">#{{ r.id }} — {{ r.failureDescription.slice(0, 40) }}</option>
          </select>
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
