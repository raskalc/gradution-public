<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import DataTable from '../components/DataTable.vue'
import { canEdit } from '../auth'
import type { ClientResponse } from '../api/types'

const columns = [
  { key: 'id', label: 'ID' },
  { key: 'name', label: 'Название' },
  { key: 'contactPerson', label: 'Контактное лицо' },
  { key: 'phone', label: 'Телефон' },
  { key: 'email', label: 'Email' },
]

const rows = ref<ClientResponse[]>([])
const showModal = ref(false)
const editingId = ref<number | null>(null)
const loading = ref(false)
const saving = ref(false)

const form = ref({ name: '', contactPerson: '', phone: '', email: '', notes: '' })
const errors = ref<Record<string, string>>({})

async function load() {
  loading.value = true
  try {
    const { data } = await http.get<ClientResponse[]>('/clients')
    rows.value = data
  } catch {
    toast.error('Ошибка загрузки клиентов')
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  errors.value = {}
  form.value = { name: '', contactPerson: '', phone: '', email: '', notes: '' }
  showModal.value = true
}

function openEdit(row: Record<string, unknown>) {
  const c = row as unknown as ClientResponse
  editingId.value = c.id
  errors.value = {}
  form.value = {
    name: c.name,
    contactPerson: c.contactPerson ?? '',
    phone: c.phone ?? '',
    email: c.email ?? '',
    notes: c.notes ?? '',
  }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (!form.value.name.trim()) errors.value.name = 'Введите название'
  if (form.value.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.value.email))
    errors.value.email = 'Некорректный email'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    if (editingId.value) {
      await http.put(`/clients/${editingId.value}`, form.value)
      toast.success('Клиент обновлён')
    } else {
      await http.post('/clients', form.value)
      toast.success('Клиент создан')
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
  if (!confirm('Удалить клиента?')) return
  try {
    await http.delete(`/clients/${row.id}`)
    toast.success('Клиент удалён')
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
      <h1>Клиенты</h1>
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
      :title="editingId ? 'Редактировать клиента' : 'Новый клиент'"
      @close="showModal = false"
    >
      <form class="form" @submit.prevent="save">
        <div class="form__field" :class="{ 'form__field--error': errors.name }">
          <label class="form__field-required">Название</label>
          <input v-model="form.name" />
          <span v-if="errors.name" class="form__field-error">{{ errors.name }}</span>
        </div>
        
        <div class="form__field">
          <label>Контактное лицо</label>
          <input v-model="form.contactPerson" />
        </div>
        
        <div class="form__field">
          <label>Телефон</label>
          <input v-model="form.phone" />
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.email }">
          <label>Email</label>
          <input v-model="form.email" type="email" />
          <span v-if="errors.email" class="form__field-error">{{ errors.email }}</span>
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
