<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import { canEdit } from '../auth'
import type { SaleResponse, ClientResponse, NomenclatureResponse, SiteResponse } from '../api/types'
import { SaleStatus } from '../api/types'
import { saleStatusLabels } from '../api/enumLabels'

const sales = ref<SaleResponse[]>([])
const clients = ref<ClientResponse[]>([])
const nomenclature = ref<NomenclatureResponse[]>([])
const sites = ref<SiteResponse[]>([])
const showModal = ref(false)
const loading = ref(false)
const saving = ref(false)

const clientMap = computed(() => {
  const map: Record<number, string> = {}
  clients.value.forEach(c => { map[c.id] = c.name })
  return map
})

const nomenclatureMap = computed(() => {
  const map: Record<number, NomenclatureResponse> = {}
  nomenclature.value.forEach(n => { map[n.id] = n })
  return map
})

function emptyItem() {
  return { nomenclatureId: null as number | null, serialNumber: '', quantity: 1, unitPrice: 0, isReplacement: false }
}

const form = ref({
  clientId: null as number | null,
  siteId: null as number | null,
  saleDate: '',
  notes: '',
  items: [emptyItem()],
})
const errors = ref<Record<string, string>>({})

const filteredSites = computed(() => {
  if (!form.value.clientId) return []
  return sites.value.filter(s => s.clientId === form.value.clientId)
})

watch(() => form.value.clientId, () => {
  form.value.siteId = null
  if (form.value.clientId) loadSites(form.value.clientId)
})

async function loadSites(clientId: number) {
  try {
    const { data } = await http.get<SiteResponse[]>(`/sites?clientId=${clientId}`)
    sites.value = data
  } catch {
    sites.value = []
  }
}

async function load() {
  loading.value = true
  try {
    const { data } = await http.get<SaleResponse[]>('/sales')
    sales.value = data
  } catch {
    toast.error('Ошибка загрузки продаж')
  } finally {
    loading.value = false
  }
}

async function loadClients() {
  try {
    const { data } = await http.get<ClientResponse[]>('/clients')
    clients.value = data
  } catch {
    toast.error('Ошибка загрузки клиентов')
  }
}

async function loadNomenclature() {
  try {
    const { data } = await http.get<NomenclatureResponse[]>('/nomenclature')
    nomenclature.value = data
  } catch {
    toast.error('Ошибка загрузки номенклатуры')
  }
}

function openCreate() {
  errors.value = {}
  form.value = { clientId: null, siteId: null, saleDate: '', notes: '', items: [emptyItem()] }
  sites.value = []
  showModal.value = true
}

function addItem() {
  form.value.items.push(emptyItem())
}

function removeItem(index: number) {
  form.value.items.splice(index, 1)
}

function onNomenclatureChange(index: number) {
  const item = form.value.items[index]
  if (item.nomenclatureId) {
    const nom = nomenclatureMap.value[item.nomenclatureId]
    if (nom) {
      item.unitPrice = nom.price ?? 0
      item.serialNumber = nom.serialNumber ?? ''
    }
  }
}

function validate() {
  errors.value = {}
  if (!form.value.clientId) errors.value.clientId = 'Выберите клиента'
  if (!form.value.saleDate) errors.value.saleDate = 'Выберите дату'
  if (form.value.items.length === 0 || form.value.items.some(i => !i.nomenclatureId))
    errors.value.items = 'Добавьте хотя бы одну позицию'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    await http.post('/sales', form.value)
    toast.success('Продажа создана')
    showModal.value = false
    await load()
  } catch (e: any) {
    toast.fromError(e, 'Ошибка сохранения')
  } finally {
    saving.value = false
  }
}

async function updateStatus(id: number, status: SaleStatus) {
  try {
    await http.put(`/sales/${id}/status`, { status })
    toast.success('Статус обновлён')
    await load()
  } catch {
    toast.error('Ошибка обновления статуса')
  }
}

async function remove(id: number) {
  if (!confirm('Удалить продажу?')) return
  try {
    await http.delete(`/sales/${id}`)
    toast.success('Продажа удалена')
    await load()
  } catch {
    toast.error('Ошибка удаления')
  }
}

onMounted(async () => {
  await Promise.all([load(), loadClients(), loadNomenclature()])
})
</script>

<template>
  <div>
    <div class="page-header">
      <h1>Продажи</h1>
      <button v-if="canEdit()" class="btn btn--primary" @click="openCreate">Новая продажа</button>
    </div>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    
    <table v-else class="data-table">
      <thead>
        <tr>
          <th>ID</th>
          <th>Клиент</th>
          <th>Дата</th>
          <th>Статус</th>
          <th>Позиций</th>
          <th v-if="canEdit()">Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="sale in sales" :key="sale.id">
          <td>{{ sale.id }}</td>
          <td>{{ clientMap[sale.clientId] ?? sale.clientId }}</td>
          <td>{{ new Date(sale.saleDate).toLocaleDateString() }}</td>
          <td>
            <span class="status-badge" :class="`status--${sale.status}`">{{ saleStatusLabels[sale.status] }}</span>
          </td>
          <td>{{ sale.items?.length ?? 0 }}</td>
          <td v-if="canEdit()">
            <div class="row-actions">
              <select class="status-select" @change="e => updateStatus(sale.id, (e.target as HTMLSelectElement).value as SaleStatus)">
                <option v-for="(label, key) in saleStatusLabels" :key="key" :value="key" :selected="key === sale.status">{{ label }}</option>
              </select>
              <button class="btn btn--sm btn--danger" @click="remove(sale.id)">Удалить</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
    
    <Modal v-if="showModal" title="Новая продажа" size="lg" @close="showModal = false">
      <form class="form sale-form" @submit.prevent="save">
        <div class="form__row">
          <div class="form__field" :class="{ 'form__field--error': errors.clientId }">
            <label class="form__field-required">Клиент</label>
            <select v-model="form.clientId">
              <option :value="null" disabled>-- Выберите клиента --</option>
              <option v-for="c in clients" :key="c.id" :value="c.id">{{ c.name }}</option>
            </select>
            <span v-if="errors.clientId" class="form__field-error">{{ errors.clientId }}</span>
          </div>
          <div class="form__field">
            <label>Площадка</label>
            <select v-model="form.siteId" :disabled="!form.clientId">
              <option :value="null">-- Не выбрана --</option>
              <option v-for="s in filteredSites" :key="s.id" :value="s.id">{{ s.name }} ({{ s.city }})</option>
            </select>
          </div>
        </div>
        
        <div class="form__row">
          <div class="form__field" :class="{ 'form__field--error': errors.saleDate }">
            <label class="form__field-required">Дата продажи</label>
            <input v-model="form.saleDate" type="datetime-local" />
            <span v-if="errors.saleDate" class="form__field-error">{{ errors.saleDate }}</span>
          </div>
          <div class="form__field">
            <label>Примечания</label>
            <input v-model="form.notes" placeholder="Примечания" />
          </div>
        </div>
        
        <h4>Позиции</h4>
        <div v-for="(item, i) in form.items" :key="i" class="sale-item">
          <div class="form__field sale-item__nom">
            <select v-model="item.nomenclatureId" @change="onNomenclatureChange(i)">
              <option :value="null" disabled>-- Номенклатура --</option>
              <option v-for="n in nomenclature" :key="n.id" :value="n.id">{{ n.name }} ({{ n.price ?? 0 }} руб.)</option>
            </select>
          </div>
          <div class="form__field sale-item__sn">
            <input v-model="item.serialNumber" placeholder="Серийный номер" />
          </div>
          <div class="form__field sale-item__qty">
            <input v-model.number="item.quantity" type="number" min="1" placeholder="Кол-во" />
          </div>
          <div class="form__field sale-item__price">
            <input v-model.number="item.unitPrice" type="number" step="0.01" placeholder="Цена" />
          </div>
          <label class="sale-item__repl">
            <input type="checkbox" v-model="item.isReplacement" /> Замена
          </label>
          <button type="button" class="btn btn--sm btn--danger" @click="removeItem(i)" :disabled="form.items.length === 1">X</button>
        </div>
        <button type="button" class="btn btn--secondary" @click="addItem">+ Позиция</button>
        <span v-if="errors.items" class="form__field-error">{{ errors.items }}</span>
      </form>
      
      <template #footer>
        <button class="btn btn--secondary" @click="showModal = false">Отмена</button>
        <button class="btn btn--primary" :disabled="saving" @click="save">
          {{ saving ? 'Сохранение...' : 'Сохранить' }}
        </button>
      </template>
    </Modal>
  </div>
</template>

<style scoped>
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.status-badge {
  display: inline-block;
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 0.8rem;
  font-weight: 500;
  background: var(--color-bg);
  color: var(--color-text-secondary);
}
.status--Draft     { background: #eceff1; color: #546e7a; }
.status--Confirmed { background: #e3f2fd; color: #1565c0; }
.status--Delivered { background: #f3e5f5; color: #6a1b9a; }
.status--Completed { background: #e8f5e9; color: #2e7d32; }

.row-actions {
  display: flex;
  align-items: center;
  gap: 0.5rem;
}
.status-select {
  padding: 4px 8px;
  border: 1px solid var(--color-border);
  border-radius: 6px;
  font-size: 0.85rem;
  background: var(--color-bg);
  color: var(--color-text);
  cursor: pointer;
}
.sale-form { max-width: 100%; margin: 0; border: none; padding: 0; background: transparent; }
.sale-form h4 { margin: 1rem 0 0.5rem; }
.sale-item {
  display: flex;
  gap: 0.5rem;
  align-items: flex-end;
  margin-bottom: 0.5rem;
  flex-wrap: wrap;
}
.sale-item__nom { flex: 3; min-width: 200px; }
.sale-item__sn { flex: 2; min-width: 120px; }
.sale-item__qty { flex: 1; min-width: 70px; }
.sale-item__price { flex: 1; min-width: 90px; }
.sale-item__repl {
  display: flex;
  align-items: center;
  gap: 0.25rem;
  white-space: nowrap;
}
</style>
