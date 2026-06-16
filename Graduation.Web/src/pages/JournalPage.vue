<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import DataTable from '../components/DataTable.vue'
import { canEdit } from '../auth'
import type { MaintenanceJournalEntryResponse, NomenclatureResponse, ScheduledMaintenanceResponse, UnplannedRepairResponse } from '../api/types'

const machines = ref<NomenclatureResponse[]>([])
const scheduledList = ref<ScheduledMaintenanceResponse[]>([])
const repairsList = ref<UnplannedRepairResponse[]>([])
const rows = ref<MaintenanceJournalEntryResponse[]>([])
const showModal = ref(false)
const editingId = ref<number | null>(null)
const loading = ref(false)
const saving = ref(false)

const nomenclatureMap = ref<Record<number, string>>({})

const form = ref({
  nomenclatureId: 0, entryDateTime: '', workDescription: '', operatingHoursAtEntry: null as number | null,
  clearedForOperation: true, clearanceNotes: '', performedByUserId: null as string | null,
  scheduledMaintenanceId: null as number | null, unplannedRepairId: null as number | null,
})
const errors = ref<Record<string, string>>({})

const columns = [
  { key: 'entryNumber', label: '№' },
  { key: 'nomenclatureId', label: 'Станок', format: (v: unknown) => nomenclatureMap.value[v as number] ?? String(v) },
  { key: 'entryDateTime', label: 'Дата', format: (v: unknown) => v ? new Date(v as string).toLocaleString('ru') : '' },
  { key: 'workDescription', label: 'Описание работ' },
  { key: 'performedByUserId', label: 'Пользователь', format: (v: unknown) => v ? String(v) : '—' },
  { key: 'operatingHoursAtEntry', label: 'Моточасы' },
  { key: 'clearedForOperation', label: 'Допуск', format: (v: unknown) => (v ? 'Да' : 'Нет') },
]

async function load() {
  loading.value = true
  try {
    const [mRes, sRes, rRes, jRes] = await Promise.all([
      http.get<NomenclatureResponse[]>('/nomenclature', { params: { type: 1 } }),
      http.get<ScheduledMaintenanceResponse[]>('/scheduledmaintenances'),
      http.get<UnplannedRepairResponse[]>('/unplannedrepairs'),
      http.get<MaintenanceJournalEntryResponse[]>('/maintenancejournalentries'),
    ])
    machines.value = mRes.data
    scheduledList.value = sRes.data
    repairsList.value = rRes.data
    rows.value = jRes.data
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
    nomenclatureId: 0, entryDateTime: new Date().toISOString().slice(0, 16), workDescription: '',
    operatingHoursAtEntry: null, clearedForOperation: true, clearanceNotes: '',
    performedByUserId: null, scheduledMaintenanceId: null, unplannedRepairId: null,
  }
  showModal.value = true
}

function openEdit(row: Record<string, unknown>) {
  const j = row as unknown as MaintenanceJournalEntryResponse
  editingId.value = j.id
  errors.value = {}
  form.value = {
    nomenclatureId: j.nomenclatureId,
    entryDateTime: j.entryDateTime ? new Date(j.entryDateTime).toISOString().slice(0, 16) : '',
    workDescription: j.workDescription, operatingHoursAtEntry: j.operatingHoursAtEntry,
    clearedForOperation: j.clearedForOperation, clearanceNotes: j.clearanceNotes ?? '',
    performedByUserId: j.performedByUserId, scheduledMaintenanceId: j.scheduledMaintenanceId,
    unplannedRepairId: j.unplannedRepairId,
  }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (form.value.nomenclatureId <= 0) errors.value.nomenclatureId = 'Выберите станок'
  if (!form.value.workDescription.trim() || form.value.workDescription.length < 3)
    errors.value.workDescription = 'Описание должно быть не менее 3 символов'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    const body = { ...form.value, entryDateTime: new Date(form.value.entryDateTime).toISOString() }
    if (editingId.value) {
      await http.put(`/maintenancejournalentries/${editingId.value}`, body)
      toast.success('Запись обновлена')
    } else {
      await http.post('/maintenancejournalentries', body)
      toast.success('Запись создана')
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
  if (!confirm('Удалить запись журнала?')) return
  try {
    await http.delete(`/maintenancejournalentries/${row.id}`)
    toast.success('Запись удалена')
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
      <h1>Журнал ТОиР</h1>
      <button v-if="canEdit()" class="btn btn--primary" @click="openCreate">Добавить запись</button>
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
      :title="editingId ? 'Редактировать запись' : 'Новая запись журнала'"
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
          <label>Дата и время</label>
          <input v-model="form.entryDateTime" type="datetime-local" />
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.workDescription }">
          <label class="form__field-required">Описание работ</label>
          <textarea v-model="form.workDescription" rows="3" />
          <span v-if="errors.workDescription" class="form__field-error">{{ errors.workDescription }}</span>
        </div>
        
        <div class="form__field">
          <label>Пользователь (ID)</label>
          <input v-model="form.performedByUserId" placeholder="ID пользователя (необязательно)" />
        </div>
        
        <div class="form__field">
          <label>Моточасы</label>
          <input v-model.number="form.operatingHoursAtEntry" type="number" min="0" />
        </div>
        
        <div class="form__field">
          <label><input type="checkbox" v-model="form.clearedForOperation" /> Допуск к эксплуатации</label>
        </div>
        
        <div class="form__field">
          <label>Комментарий к допуску</label>
          <textarea v-model="form.clearanceNotes" rows="2" />
        </div>
        
        <div class="form__field">
          <label>Плановое ТО (опционально)</label>
          <select v-model="form.scheduledMaintenanceId">
            <option :value="null">-- нет --</option>
            <option v-for="s in scheduledList" :key="s.id" :value="s.id">#{{ s.id }} — {{ nomenclatureMap[s.nomenclatureId] }}</option>
          </select>
        </div>
        
        <div class="form__field">
          <label>Внеплановый ремонт (опционально)</label>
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
