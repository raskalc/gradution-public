<script setup lang="ts">
import { ref, onMounted, watch } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import { canEdit } from '../auth'
import type { NomenclatureResponse, ClientResponse, SiteResponse } from '../api/types'
import { NomenclatureType } from '../api/types'

const items = ref<NomenclatureResponse[]>([])
const parentOptions = ref<NomenclatureResponse[]>([])
const clients = ref<ClientResponse[]>([])
const sites = ref<SiteResponse[]>([])
const typeFilter = ref<NomenclatureType | ''>('')
const showModal = ref(false)
const editId = ref<number | null>(null)
const loading = ref(false)
const saving = ref(false)

const form = ref({
  name: '',
  description: '',
  price: null as number | null,
  serialNumber: '',
  type: NomenclatureType.Machine,
  parentNomenclatureId: null as number | null,
  currentOperatingHours: null as number | null,
  serviceLifeHours: null as number | null,
  clientId: null as number | null,
  siteId: null as number | null,
})

const errors = ref<Record<string, string>>({})

const typeLabels: Record<number, string> = {
  [NomenclatureType.Machine]: 'Станок',
  [NomenclatureType.Assembly]: 'Агрегат',
  [NomenclatureType.Part]: 'Деталь',
  [NomenclatureType.Consumable]: 'Расходник',
}

async function load() {
  loading.value = true
  try {
    const params: any = {}
    if (typeFilter.value !== '') params.type = typeFilter.value
    const { data } = await http.get<NomenclatureResponse[]>('/nomenclature', { params })
    items.value = data
  } catch {
    toast.error('Ошибка загрузки номенклатуры')
  } finally {
    loading.value = false
  }
}

async function loadParentOptions() {
  try {
    const { data } = await http.get<NomenclatureResponse[]>('/nomenclature')
    parentOptions.value = data
  } catch {
    // silently fail
  }
}

async function loadClients() {
  try {
    const { data } = await http.get<ClientResponse[]>('/clients')
    clients.value = data
  } catch {
    // silently fail
  }
}

async function loadSites(clientId: number | null) {
  if (!clientId) { sites.value = []; return }
  try {
    const { data } = await http.get<SiteResponse[]>(`/sites?clientId=${clientId}`)
    sites.value = data
  } catch {
    sites.value = []
  }
}

watch(() => form.value.clientId, (id) => {
  form.value.siteId = null
  loadSites(id)
})

function openCreate() {
  editId.value = null
  errors.value = {}
  form.value = {
    name: '', description: '', price: null, serialNumber: '',
    type: NomenclatureType.Machine, parentNomenclatureId: null,
    currentOperatingHours: null, serviceLifeHours: null,
    clientId: null, siteId: null,
  }
  showModal.value = true
}

function openEdit(item: NomenclatureResponse) {
  editId.value = item.id
  errors.value = {}
  form.value = {
    name: item.name,
    description: item.description || '',
    price: item.price,
    serialNumber: item.serialNumber || '',
    type: item.type,
    parentNomenclatureId: item.parentNomenclatureId,
    currentOperatingHours: item.currentOperatingHours,
    serviceLifeHours: item.serviceLifeHours,
    clientId: item.clientId,
    siteId: item.siteId,
  }
  if (form.value.clientId) loadSites(form.value.clientId)
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (!form.value.name.trim()) errors.value.name = 'Введите название'
  if (form.value.price !== null && form.value.price < 0) errors.value.price = 'Цена не может быть отрицательной'
  if (form.value.currentOperatingHours !== null && form.value.currentOperatingHours < 0) errors.value.currentOperatingHours = 'Некорректное значение'
  if (form.value.serviceLifeHours !== null && form.value.serviceLifeHours < 0) errors.value.serviceLifeHours = 'Некорректное значение'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    const payload = { ...form.value }
    if (editId.value) {
      await http.put(`/nomenclature/${editId.value}`, payload)
      toast.success('Номенклатура обновлена')
    } else {
      await http.post('/nomenclature', payload)
      toast.success('Номенклатура создана')
    }
    showModal.value = false
    editId.value = null
    await load()
    await loadParentOptions()
  } catch (e: any) {
    toast.fromError(e, 'Ошибка сохранения')
  } finally {
    saving.value = false
  }
}

async function remove(id: number) {
  if (!confirm('Удалить?')) return
  try {
    await http.delete(`/nomenclature/${id}`)
    toast.success('Номенклатура удалена')
    await load()
  } catch {
    toast.error('Ошибка удаления')
  }
}

onMounted(() => { load(); loadParentOptions(); loadClients() })
</script>

<template>
  <div>
    <div class="page-header">
      <h1>Номенклатура</h1>
      <div class="toolbar">
        <select v-model="typeFilter" @change="load">
          <option value="">Все типы</option>
          <option v-for="(label, key) in typeLabels" :key="key" :value="Number(key)">{{ label }}</option>
        </select>
        <button v-if="canEdit()" class="btn btn--primary" @click="openCreate">Добавить</button>
      </div>
    </div>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    
    <table v-else class="data-table">
      <thead>
        <tr>
          <th>Название</th>
          <th>Тип</th>
          <th>Серийный номер</th>
          <th>Клиент</th>
          <th>Цена</th>
          <th>Моточасы</th>
          <th v-if="canEdit()">Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.name }}</td>
          <td>
            <span class="type-badge" :class="`type--${item.type}`">
              {{ typeLabels[item.type] || item.type }}
            </span>
          </td>
          <td>{{ item.serialNumber || '—' }}</td>
          <td>{{ item.clientId ? (clients.find(c => c.id === item.clientId)?.name ?? `#${item.clientId}`) : '—' }}</td>
          <td>{{ item.price ? item.price.toFixed(2) : '—' }}</td>
          <td>{{ item.currentOperatingHours ?? '—' }}</td>
          <td v-if="canEdit()">
            <button class="btn btn--sm btn--primary" @click="openEdit(item)">Ред.</button>
            <button class="btn btn--sm btn--danger" @click="remove(item.id)">Уд.</button>
          </td>
        </tr>
      </tbody>
    </table>
    
    <Modal
      v-if="showModal"
      :title="editId ? 'Редактировать номенклатуру' : 'Новая номенклатура'"
      @close="showModal = false"
    >
      <form class="form" @submit.prevent="save">
        <div class="form__field" :class="{ 'form__field--error': errors.name }">
          <label class="form__field-required">Название</label>
          <input v-model="form.name" />
          <span v-if="errors.name" class="form__field-error">{{ errors.name }}</span>
        </div>
        
        <div class="form__field">
          <label>Тип</label>
          <select v-model.number="form.type">
            <option v-for="(l, k) in typeLabels" :key="k" :value="Number(k)">{{ l }}</option>
          </select>
        </div>
        
        <div class="form__field">
          <label>Серийный номер</label>
          <input v-model="form.serialNumber" />
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.price }">
          <label>Цена</label>
          <input v-model.number="form.price" type="number" step="0.01" />
          <span v-if="errors.price" class="form__field-error">{{ errors.price }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.currentOperatingHours }">
          <label>Моточасы</label>
          <input v-model.number="form.currentOperatingHours" type="number" />
          <span v-if="errors.currentOperatingHours" class="form__field-error">{{ errors.currentOperatingHours }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.serviceLifeHours }">
          <label>Ресурс</label>
          <input v-model.number="form.serviceLifeHours" type="number" />
          <span v-if="errors.serviceLifeHours" class="form__field-error">{{ errors.serviceLifeHours }}</span>
        </div>
        
        <div class="form__field">
          <label>Клиент</label>
          <select v-model.number="form.clientId">
            <option :value="null">— не привязан —</option>
            <option v-for="c in clients" :key="c.id" :value="c.id">{{ c.name }}</option>
          </select>
        </div>

        <div class="form__field">
          <label>Объект</label>
          <select v-model.number="form.siteId" :disabled="!form.clientId">
            <option :value="null">— не указан —</option>
            <option v-for="s in sites" :key="s.id" :value="s.id">{{ s.name }} ({{ s.city }})</option>
          </select>
        </div>

        <div class="form__field">
          <label>Родитель</label>
          <select v-model.number="form.parentNomenclatureId">
            <option :value="null">—</option>
            <option v-for="i in parentOptions" :key="i.id" :value="i.id">{{ i.name }}</option>
          </select>
        </div>
        
        <div class="form__field">
          <label>Описание</label>
          <textarea v-model="form.description" rows="2" />
        </div>
      </form>
      
      <template #footer>
        <button class="btn btn--secondary" @click="showModal = false">Отмена</button>
        <button class="btn btn--primary" :disabled="saving" @click="save">
          {{ saving ? 'Сохранение...' : (editId ? 'Сохранить' : 'Создать') }}
        </button>
      </template>
    </Modal>
  </div>
</template>

<style scoped>
.toolbar { display: flex; gap: 1rem; align-items: center; }
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.form { max-width: 100%; margin: 0; border: none; padding: 0; background: transparent; }

.type-badge {
  display: inline-block;
  padding: 2px 8px;
  border-radius: 4px;
  font-size: 0.8rem;
  font-weight: 500;
  background: var(--color-bg);
}

.type--1 { background: #e3f2fd; color: #1565c0; }
.type--2 { background: #f3e5f5; color: #6a1b9a; }
.type--3 { background: #e8f5e9; color: #2e7d32; }
.type--4 { background: #fff3e0; color: #e65100; }
</style>
