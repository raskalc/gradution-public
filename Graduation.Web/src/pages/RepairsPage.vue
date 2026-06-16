<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import DataTable from '../components/DataTable.vue'
import { canEdit } from '../auth'
import type { UnplannedRepairResponse, NomenclatureResponse } from '../api/types'
import { NomenclatureType, FailureCategory, FailureSeverity } from '../api/types'
import { failureCategoryLabels, failureSeverityLabels, repairStatusLabels, enumOptions } from '../api/enumLabels'
import type { RepairStatus } from '../api/types'

const catOptions = enumOptions(failureCategoryLabels)
const sevOptions = enumOptions(failureSeverityLabels)

const machines = ref<NomenclatureResponse[]>([])
const childNodes = ref<NomenclatureResponse[]>([])
const rows = ref<UnplannedRepairResponse[]>([])
const showModal = ref(false)
const editingId = ref<number | null>(null)
const loading = ref(false)
const saving = ref(false)

const nomenclatureMap = ref<Record<number, string>>({})

const form = ref({
  nomenclatureId: 0,
  affectedNomenclatureId: null as number | null,
  reportedAt: '',
  failureDescription: '',
  category: FailureCategory.Mechanical as number,
  severity: FailureSeverity.Minor as number,
  operatingHoursAtFailure: 0,
  isClientRequest: false,
  requestedByClientId: null as number | null,
})

const errors = ref<Record<string, string>>({})

const columns = [
  { key: 'id', label: 'ID' },
  { key: 'nomenclatureId', label: 'Станок', format: (v: unknown) => nomenclatureMap.value[v as number] ?? String(v) },
  { key: 'failureDescription', label: 'Неисправность' },
  { key: 'category', label: 'Категория', format: (v: unknown) => failureCategoryLabels[v as FailureCategory] ?? String(v) },
  { key: 'severity', label: 'Серьёзность', format: (v: unknown) => failureSeverityLabels[v as FailureSeverity] ?? String(v) },
  { key: 'status', label: 'Статус', format: (v: unknown) => repairStatusLabels[v as RepairStatus] ?? String(v) },
  { key: 'reportedAt', label: 'Дата', format: (v: unknown) => v ? new Date(v as string).toLocaleString('ru') : '' },
  { key: 'operatingHoursAtFailure', label: 'Моточасы' },
]

watch(() => form.value.nomenclatureId, async (mid) => {
  if (mid > 0) {
    try {
      const { data } = await http.get<NomenclatureResponse[]>('/nomenclature', { params: { parentId: mid } })
      childNodes.value = data
    } catch {
      childNodes.value = []
    }
  } else {
    childNodes.value = []
  }
})

async function load() {
  loading.value = true
  try {
    const [mRes, rRes] = await Promise.all([
      http.get<NomenclatureResponse[]>('/nomenclature', { params: { type: NomenclatureType.Machine } }),
      http.get<UnplannedRepairResponse[]>('/unplannedrepairs'),
    ])
    machines.value = mRes.data
    rows.value = rRes.data
    nomenclatureMap.value = Object.fromEntries(mRes.data.map((n) => [n.id, `${n.name} (${n.serialNumber ?? ''})`]))
  } catch {
    toast.error('Ошибка загрузки')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  errors.value = {}
  form.value = {
    nomenclatureId: 0, affectedNomenclatureId: null, reportedAt: new Date().toISOString().slice(0, 16),
    failureDescription: '', category: FailureCategory.Mechanical, severity: FailureSeverity.Minor,
    operatingHoursAtFailure: 0, isClientRequest: false, requestedByClientId: null,
  }
  showModal.value = true
}

function openEdit(row: Record<string, unknown>) {
  const r = row as unknown as UnplannedRepairResponse
  editingId.value = r.id
  errors.value = {}
  form.value = {
    nomenclatureId: r.nomenclatureId, affectedNomenclatureId: r.affectedNomenclatureId,
    reportedAt: r.reportedAt ? new Date(r.reportedAt).toISOString().slice(0, 16) : '',
    failureDescription: r.failureDescription, category: r.category, severity: r.severity,
    operatingHoursAtFailure: r.operatingHoursAtFailure, isClientRequest: r.isClientRequest,
    requestedByClientId: r.requestedByClientId,
  }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (form.value.nomenclatureId <= 0) errors.value.nomenclatureId = 'Выберите станок'
  if (!form.value.failureDescription.trim() || form.value.failureDescription.length < 5)
    errors.value.failureDescription = 'Описание должно быть не менее 5 символов'
  if (form.value.operatingHoursAtFailure < 0) errors.value.operatingHoursAtFailure = 'Некорректное значение'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    const body = { ...form.value, reportedAt: new Date(form.value.reportedAt).toISOString() }
    if (editingId.value) {
      await http.put(`/unplannedrepairs/${editingId.value}`, body)
      toast.success('Ремонт обновлён')
    } else {
      await http.post('/unplannedrepairs', body)
      toast.success('Ремонт создан')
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
  if (!confirm('Удалить запись о ремонте?')) return
  try {
    await http.delete(`/unplannedrepairs/${row.id}`)
    toast.success('Ремонт удалён')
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
      <h1>Внеплановые ремонты</h1>
      <button v-if="canEdit()" class="btn btn--primary" @click="openCreate">Сообщить о поломке</button>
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
      :title="editingId ? 'Редактировать ремонт' : 'Новый ремонт'"
      @close="showModal = false"
    >
      <form class="form" @submit.prevent="save">
        <div class="form__field" :class="{ 'form__field--error': errors.nomenclatureId }">
          <label class="form__field-required">Станок</label>
          <select v-model.number="form.nomenclatureId">
            <option :value="0" disabled>-- выберите --</option>
            <option v-for="m in machines" :key="m.id" :value="m.id">{{ m.name }} ({{ m.serialNumber ?? '' }})</option>
          </select>
          <span v-if="errors.nomenclatureId" class="form__field-error">{{ errors.nomenclatureId }}</span>
        </div>
        
        <div class="form__field">
          <label>Повреждённый узел</label>
          <select v-model="form.affectedNomenclatureId">
            <option :value="null">-- не указан --</option>
            <option v-for="c in childNodes" :key="c.id" :value="c.id">{{ c.name }}</option>
          </select>
        </div>
        
        <div class="form__field">
          <label>Дата обнаружения</label>
          <input v-model="form.reportedAt" type="datetime-local" />
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.failureDescription }">
          <label class="form__field-required">Описание неисправности</label>
          <textarea v-model="form.failureDescription" rows="3" />
          <span v-if="errors.failureDescription" class="form__field-error">{{ errors.failureDescription }}</span>
        </div>
        
        <div class="form__field">
          <label>Категория</label>
          <select v-model.number="form.category">
            <option v-for="opt in catOptions" :key="opt.value" :value="opt.value">{{ opt.label }}</option>
          </select>
        </div>
        
        <div class="form__field">
          <label>Серьёзность</label>
          <select v-model.number="form.severity">
            <option v-for="opt in sevOptions" :key="opt.value" :value="opt.value">{{ opt.label }}</option>
          </select>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.operatingHoursAtFailure }">
          <label class="form__field-required">Моточасы при поломке</label>
          <input v-model.number="form.operatingHoursAtFailure" type="number" min="0" />
          <span v-if="errors.operatingHoursAtFailure" class="form__field-error">{{ errors.operatingHoursAtFailure }}</span>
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
