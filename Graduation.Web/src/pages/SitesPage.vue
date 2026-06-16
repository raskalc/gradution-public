<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import DataTable from '../components/DataTable.vue'
import { canEdit } from '../auth'
import type { SiteResponse, ClientResponse } from '../api/types'

const clients = ref<ClientResponse[]>([])
const clientMap = ref<Record<number, string>>({})
const rows = ref<SiteResponse[]>([])
const showModal = ref(false)
const editingId = ref<number | null>(null)
const loading = ref(false)
const saving = ref(false)

const form = ref({ name: '', region: '', city: '', address: '', clientId: 0 })
const errors = ref<Record<string, string>>({})

const columns = [
  { key: 'id', label: 'ID' },
  { key: 'clientId', label: 'Клиент', format: (v: unknown) => clientMap.value[v as number] ?? String(v) },
  { key: 'name', label: 'Объект' },
  { key: 'region', label: 'Регион' },
  { key: 'city', label: 'Город' },
  { key: 'address', label: 'Адрес' },
]

async function load() {
  loading.value = true
  try {
    const [cRes, sRes] = await Promise.all([
      http.get<ClientResponse[]>('/clients'),
      http.get<SiteResponse[]>('/sites'),
    ])
    clients.value = cRes.data
    rows.value = sRes.data
    clientMap.value = Object.fromEntries(cRes.data.map(c => [c.id, c.name]))
  } catch {
    toast.error('Ошибка загрузки')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  errors.value = {}
  form.value = { name: '', region: '', city: '', address: '', clientId: 0 }
  showModal.value = true
}

function openEdit(row: Record<string, unknown>) {
  const s = row as unknown as SiteResponse
  editingId.value = s.id
  errors.value = {}
  form.value = { name: s.name, region: s.region, city: s.city, address: s.address ?? '', clientId: s.clientId }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (!form.value.name.trim()) errors.value.name = 'Введите название'
  if (!form.value.region.trim()) errors.value.region = 'Введите регион'
  if (!form.value.city.trim()) errors.value.city = 'Введите город'
  if (form.value.clientId <= 0) errors.value.clientId = 'Выберите клиента'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    if (editingId.value) {
      await http.put(`/sites/${editingId.value}`, form.value)
      toast.success('Объект обновлён')
    } else {
      await http.post('/sites', form.value)
      toast.success('Объект создан')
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
  if (!confirm('Удалить объект?')) return
  try {
    await http.delete(`/sites/${row.id}`)
    toast.success('Объект удалён')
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
      <h1>Объекты</h1>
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
      :title="editingId ? 'Редактировать объект' : 'Новый объект'"
      @close="showModal = false"
    >
      <form class="form" @submit.prevent="save">
        <div class="form__field" :class="{ 'form__field--error': errors.clientId }">
          <label class="form__field-required">Клиент</label>
          <select v-model.number="form.clientId">
            <option :value="0" disabled>-- выберите --</option>
            <option v-for="c in clients" :key="c.id" :value="c.id">{{ c.name }}</option>
          </select>
          <span v-if="errors.clientId" class="form__field-error">{{ errors.clientId }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.name }">
          <label class="form__field-required">Название объекта</label>
          <input v-model="form.name" />
          <span v-if="errors.name" class="form__field-error">{{ errors.name }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.region }">
          <label class="form__field-required">Регион</label>
          <input v-model="form.region" />
          <span v-if="errors.region" class="form__field-error">{{ errors.region }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.city }">
          <label class="form__field-required">Город</label>
          <input v-model="form.city" />
          <span v-if="errors.city" class="form__field-error">{{ errors.city }}</span>
        </div>
        
        <div class="form__field">
          <label>Адрес</label>
          <input v-model="form.address" />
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
