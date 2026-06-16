<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import Modal from '../components/Modal.vue'
import DataTable, { type Column } from '../components/DataTable.vue'
import { auth } from '../auth'
import type { ClientResponse, UserListItemResponse } from '../api/types'

const clients = ref<ClientResponse[]>([])
const users = ref<UserListItemResponse[]>([])
const showModal = ref(false)
const loading = ref(false)
const saving = ref(false)

const form = ref({ email: '', password: '', role: 'Client' as string, clientId: null as number | null })
const errors = ref<Record<string, string>>({})

const roles = ['Administrator', 'ChiefTechnician', 'Client']

const currentUserEmail = computed(() => auth.user?.email ?? null)

const clientNameById = computed(() => {
  const map: Record<number, string> = {}
  clients.value.forEach(c => { map[c.id] = c.name })
  return map
})

const columns = computed<Column[]>(() => [
  { key: 'email', label: 'Email' },
  { key: 'roles', label: 'Роль', format: v => Array.isArray(v) ? v.join(', ') || '—' : String(v ?? '—') },
  { key: 'client', label: 'Клиент', format: (_, row) => {
      const id = row.clientId as number | null
      return id === null || id === undefined ? '—' : (clientNameById.value[id] ?? `ID ${id}`)
    } },
])

async function loadClients() {
  try {
    const { data } = await http.get<ClientResponse[]>('/clients')
    clients.value = data
  } catch {
    toast.error('Ошибка загрузки клиентов')
  }
}

async function loadUsers() {
  loading.value = true
  try {
    const { data } = await http.get<UserListItemResponse[]>('/users')
    users.value = data
  } catch (e: any) {
    toast.fromError(e, 'Ошибка загрузки пользователей')
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  await Promise.all([loadClients(), loadUsers()])
})

function openCreate() {
  errors.value = {}
  form.value = { email: '', password: '', role: 'Client', clientId: null }
  showModal.value = true
}

function validate() {
  errors.value = {}
  if (!form.value.email.trim()) errors.value.email = 'Введите email'
  else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.value.email)) errors.value.email = 'Некорректный email'
  if (!form.value.password || form.value.password.length < 6) errors.value.password = 'Минимум 6 символов'
  return Object.keys(errors.value).length === 0
}

async function save() {
  if (!validate()) return
  saving.value = true
  try {
    const payload = {
      email: form.value.email,
      password: form.value.password,
      role: form.value.role,
      clientId: form.value.role === 'Client' ? form.value.clientId : null,
    }
    await http.post('/auth/register', payload)
    toast.success(`Учётка ${form.value.email} создана`)
    showModal.value = false
    form.value.email = ''
    form.value.password = ''
    await loadUsers()
  } catch (e: any) {
    toast.fromError(e, 'Ошибка создания')
  } finally {
    saving.value = false
  }
}

async function changeRole(user: UserListItemResponse, newRole: string) {
  if (user.roles.includes(newRole)) return
  if (!confirm(`Сменить роль для ${user.email} на ${newRole}?`)) return
  try {
    await http.put(`/users/${user.id}/role`, { role: newRole })
    toast.success('Роль изменена')
    await loadUsers()
  } catch (e: any) {
    toast.fromError(e, 'Ошибка смены роли')
  }
}

async function removeUser(user: UserListItemResponse) {
  if (user.email === currentUserEmail.value) {
    toast.warning('Нельзя удалить свою учётную запись')
    return
  }
  if (!confirm(`Удалить учётку ${user.email}?`)) return
  try {
    await http.delete(`/users/${user.id}`)
    toast.success('Пользователь удалён')
    await loadUsers()
  } catch (e: any) {
    toast.fromError(e, 'Ошибка удаления')
  }
}
</script>

<template>
  <div>
    <div class="page-header">
      <h1>Управление учётками</h1>
      <button v-if="!showModal" class="btn btn--primary" @click="openCreate">Создать учётку</button>
    </div>
    
    <div v-if="loading" class="loading">Загрузка...</div>
    <DataTable v-else :columns="columns" :rows="users">
      <template #actions="{ row }">
        <div class="row-actions">
          <select
            class="role-select"
            :value="(row as UserListItemResponse).roles[0] ?? ''"
            @change="e => changeRole(row as UserListItemResponse, (e.target as HTMLSelectElement).value)"
          >
            <option v-for="r in roles" :key="r" :value="r" :selected="(row as UserListItemResponse).roles.includes(r)">{{ r }}</option>
          </select>
          <button
            class="btn btn--sm btn--danger"
            :disabled="(row as UserListItemResponse).email === currentUserEmail"
            @click="removeUser(row as UserListItemResponse)"
          >Удалить</button>
        </div>
      </template>
    </DataTable>
    
    <Modal v-if="showModal" title="Создать учётную запись" @close="showModal = false">
      <form class="form" @submit.prevent="save">
        <div class="form__field" :class="{ 'form__field--error': errors.email }">
          <label class="form__field-required">Email</label>
          <input v-model="form.email" type="email" />
          <span v-if="errors.email" class="form__field-error">{{ errors.email }}</span>
        </div>
        
        <div class="form__field" :class="{ 'form__field--error': errors.password }">
          <label class="form__field-required">Пароль</label>
          <input v-model="form.password" type="password" />
          <span v-if="errors.password" class="form__field-error">{{ errors.password }}</span>
        </div>
        
        <div class="form__field">
          <label>Роль</label>
          <select v-model="form.role">
            <option v-for="r in roles" :key="r" :value="r">{{ r }}</option>
          </select>
        </div>
        
        <div v-if="form.role === 'Client'" class="form__field">
          <label>Привязать к клиенту</label>
          <select v-model.number="form.clientId">
            <option :value="null">— не выбран —</option>
            <option v-for="c in clients" :key="c.id" :value="c.id">{{ c.name }}</option>
          </select>
        </div>
      </form>
      
      <template #footer>
        <button class="btn btn--secondary" @click="showModal = false">Отмена</button>
        <button class="btn btn--primary" :disabled="saving" @click="save">
          {{ saving ? 'Создание...' : 'Создать' }}
        </button>
      </template>
    </Modal>
  </div>
</template>

<style scoped>
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }
.form { max-width: 100%; margin: 0; border: none; padding: 0; background: transparent; }
.row-actions { display: flex; align-items: center; gap: 0.5rem; }
.role-select {
  padding: 4px 8px;
  border: 1px solid var(--color-border);
  border-radius: 4px;
  font-size: 0.85rem;
  background: var(--color-surface);
  color: var(--color-text);
  cursor: pointer;
}
</style>
