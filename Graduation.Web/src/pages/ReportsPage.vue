<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { http } from '../api/client'
import { toast } from '../composables/toast'
import type { NomenclatureResponse, ClientResponse, ReportNomenclatureHistoryResponse, ReportUpcomingMaintenanceResponse, ReportClientSummaryResponse, ReportPartsConsumptionResponse } from '../api/types'
import { NomenclatureType } from '../api/types'

const activeTab = ref<'history' | 'upcoming' | 'client' | 'parts'>('history')
const machines = ref<NomenclatureResponse[]>([])
const clients = ref<ClientResponse[]>([])
const loading = ref(false)

// History tab
const histNomenclatureId = ref(0)
const histFrom = ref('')
const histTo = ref('')
const historyData = ref<ReportNomenclatureHistoryResponse | null>(null)

// Upcoming tab
const upcomingData = ref<ReportUpcomingMaintenanceResponse[]>([])
const upcomingClientId = ref(0)
const upcomingMaxHours = ref<number | ''>('')

const upcomingFiltered = computed(() => {
  let rows = upcomingData.value
  if (upcomingClientId.value > 0)
    rows = rows.filter(u => u.clientId === upcomingClientId.value)
  if (upcomingMaxHours.value !== '' && upcomingMaxHours.value >= 0)
    rows = rows.filter(u => u.hoursRemaining <= (upcomingMaxHours.value as number))
  return rows
})

// Client summary tab
const summaryClientId = ref(0)
const clientData = ref<ReportClientSummaryResponse | null>(null)

// Parts tab
const partsFrom = ref('')
const partsTo = ref('')
const partsNomenclatureId = ref(0)
const partsClientId = ref(0)
const partsData = ref<ReportPartsConsumptionResponse[]>([])

const machinesByClient = computed(() => {
  if (partsClientId.value === 0) return machines.value
  return machines.value.filter(m => m.clientId === partsClientId.value)
})

function defaultDateRange() {
  const now = new Date()
  const from = new Date(now.getFullYear(), now.getMonth() - 1, now.getDate())
  return {
    from: from.toISOString().slice(0, 10),
    to: now.toISOString().slice(0, 10),
  }
}

async function loadLookups() {
  try {
    const [m, c] = await Promise.all([
      http.get<NomenclatureResponse[]>('/nomenclature', { params: { type: NomenclatureType.Machine } }),
      http.get<ClientResponse[]>('/clients'),
    ])
    machines.value = m.data
    clients.value = c.data
  } catch {
    toast.error('Ошибка загрузки справочников')
  }
}

async function loadHistory() {
  loading.value = true
  try {
    const params = new URLSearchParams({ nomenclatureId: String(histNomenclatureId.value) })
    if (histFrom.value) params.set('from', new Date(histFrom.value).toISOString())
    if (histTo.value) params.set('to', new Date(histTo.value).toISOString())
    const { data } = await http.get<ReportNomenclatureHistoryResponse>(`/reports/nomenclature-history?${params}`)
    historyData.value = data
  } catch {
    toast.error('Ошибка загрузки истории')
  } finally {
    loading.value = false
  }
}

async function loadUpcoming() {
  loading.value = true
  try {
    const { data } = await http.get<ReportUpcomingMaintenanceResponse[]>('/reports/upcoming-maintenance')
    upcomingData.value = data
  } catch {
    toast.error('Ошибка загрузки')
  } finally {
    loading.value = false
  }
}

async function loadClientSummary() {
  loading.value = true
  try {
    const { data } = await http.get<ReportClientSummaryResponse>('/reports/client-summary', {
      params: { clientId: summaryClientId.value },
    })
    clientData.value = data
  } catch {
    toast.error('Ошибка загрузки отчёта')
  } finally {
    loading.value = false
  }
}

async function loadPartsConsumption() {
  loading.value = true
  try {
    const params: Record<string, string> = {}
    if (partsNomenclatureId.value > 0) params.nomenclatureId = String(partsNomenclatureId.value)
    else if (partsClientId.value > 0) params.clientId = String(partsClientId.value)
    if (partsFrom.value) params.from = new Date(partsFrom.value).toISOString()
    if (partsTo.value) params.to = new Date(partsTo.value).toISOString()
    const { data } = await http.get<ReportPartsConsumptionResponse[]>('/reports/parts-consumption', { params })
    partsData.value = data
  } catch {
    toast.error('Ошибка загрузки отчёта')
  } finally {
    loading.value = false
  }
}

function fmtDate(v: string) { return v ? new Date(v).toLocaleString('ru') : '—' }

onMounted(async () => {
  const range = defaultDateRange()
  histFrom.value = range.from
  histTo.value = range.to
  partsFrom.value = range.from
  partsTo.value = range.to
  await loadLookups()
})
</script>

<template>
  <div class="reports-page">
    <h1>Отчёты</h1>
    <div class="tabs">
      <button class="tab" :class="{ 'tab--active': activeTab === 'history' }" @click="activeTab = 'history'">История</button>
      <button class="tab" :class="{ 'tab--active': activeTab === 'upcoming' }" @click="activeTab = 'upcoming'">Предстоящее ТО</button>
      <button class="tab" :class="{ 'tab--active': activeTab === 'client' }" @click="activeTab = 'client'">По клиенту</button>
      <button class="tab" :class="{ 'tab--active': activeTab === 'parts' }" @click="activeTab = 'parts'">Расход запчастей</button>
    </div>

    <div v-if="loading" class="loading">Загрузка...</div>

    <!-- History -->
    <section v-if="activeTab === 'history'" class="report-section">
      <div class="filter-bar">
        <select v-model.number="histNomenclatureId" class="filter-select">
          <option :value="0" disabled>Выберите станок</option>
          <option v-for="n in machines" :key="n.id" :value="n.id">{{ n.name }} ({{ n.serialNumber ?? '' }})</option>
        </select>
        <label class="filter-label">С
          <input type="date" v-model="histFrom" class="filter-input" />
        </label>
        <label class="filter-label">По
          <input type="date" v-model="histTo" class="filter-input" />
        </label>
        <button class="btn btn--primary" :disabled="!histNomenclatureId" @click="loadHistory">Загрузить</button>
      </div>

      <div v-if="historyData">
        <p class="report-info">
          <strong>{{ historyData.nomenclature?.name }}</strong> — {{ historyData.nomenclature?.serialNumber }}
        </p>

        <h3>Плановые ТО ({{ historyData.scheduledMaintenances?.length ?? 0 }})</h3>
        <table v-if="historyData.scheduledMaintenances?.length" class="data-table">
          <thead>
            <tr><th>Дата</th><th>Статус</th><th>Моточасы</th><th>Примечание</th></tr>
          </thead>
          <tbody>
            <tr v-for="s in historyData.scheduledMaintenances" :key="s.id">
              <td>{{ fmtDate(s.scheduledDate) }}</td>
              <td>{{ s.status }}</td>
              <td>{{ s.scheduledAtOperatingHours }}</td>
              <td>{{ s.notes ?? '—' }}</td>
            </tr>
          </tbody>
        </table>
        <p v-else class="empty-hint">Нет плановых ТО за период</p>

        <h3>Ремонты ({{ historyData.unplannedRepairs?.length ?? 0 }})</h3>
        <table v-if="historyData.unplannedRepairs?.length" class="data-table">
          <thead>
            <tr><th>Дата</th><th>Описание</th><th>Категория</th><th>Серьёзность</th></tr>
          </thead>
          <tbody>
            <tr v-for="r in historyData.unplannedRepairs" :key="r.id">
              <td>{{ fmtDate(r.reportedAt) }}</td>
              <td>{{ r.failureDescription }}</td>
              <td>{{ r.category }}</td>
              <td>{{ r.severity }}</td>
            </tr>
          </tbody>
        </table>
        <p v-else class="empty-hint">Нет ремонтов за период</p>

        <h3>Журнал ({{ historyData.journalEntries?.length ?? 0 }})</h3>
        <table v-if="historyData.journalEntries?.length" class="data-table">
          <thead>
            <tr><th>Дата</th><th>Описание работ</th><th>Моточасы</th></tr>
          </thead>
          <tbody>
            <tr v-for="j in historyData.journalEntries" :key="j.id">
              <td>{{ fmtDate(j.entryDateTime) }}</td>
              <td>{{ j.workDescription }}</td>
              <td>{{ j.operatingHoursAtEntry }}</td>
            </tr>
          </tbody>
        </table>
        <p v-else class="empty-hint">Нет записей журнала за период</p>
      </div>
    </section>

    <!-- Upcoming -->
    <section v-if="activeTab === 'upcoming'" class="report-section">
      <div class="filter-bar">
        <select v-model.number="upcomingClientId" class="filter-select">
          <option :value="0">Все клиенты</option>
          <option v-for="c in clients" :key="c.id" :value="c.id">{{ c.name }}</option>
        </select>
        <label class="filter-label">Осталось ≤ ч.
          <input type="number" v-model.number="upcomingMaxHours" class="filter-input filter-input--sm" min="0" placeholder="без лимита" />
        </label>
        <button class="btn btn--primary" @click="loadUpcoming">Загрузить</button>
      </div>

      <p v-if="upcomingData.length" class="report-info">
        Показано: {{ upcomingFiltered.length }} из {{ upcomingData.length }}
      </p>

      <table v-if="upcomingFiltered.length" class="data-table">
        <thead>
          <tr>
            <th>Станок</th>
            <th>Серийный</th>
            <th>Вид ТО</th>
            <th>Текущие ч.</th>
            <th>Следующее при</th>
            <th>Осталось</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(u, i) in upcomingFiltered" :key="i" :class="{ 'row--warning': u.hoursRemaining <= 100, 'row--danger': u.hoursRemaining <= 20 }">
            <td>{{ u.name }}</td>
            <td>{{ u.serialNumber }}</td>
            <td>{{ u.maintenanceKindName }}</td>
            <td>{{ u.currentOperatingHours }}</td>
            <td>{{ u.nextDueAtHours }}</td>
            <td><strong>{{ u.hoursRemaining }}</strong></td>
          </tr>
        </tbody>
      </table>
      <p v-else-if="upcomingData.length" class="empty-hint">Нет записей по выбранным фильтрам</p>
    </section>

    <!-- Client summary -->
    <section v-if="activeTab === 'client'" class="report-section">
      <div class="filter-bar">
        <select v-model.number="summaryClientId" class="filter-select">
          <option :value="0" disabled>Выберите клиента</option>
          <option v-for="c in clients" :key="c.id" :value="c.id">{{ c.name }}</option>
        </select>
        <button class="btn btn--primary" :disabled="!summaryClientId" @click="loadClientSummary">Загрузить</button>
      </div>

      <div v-if="clientData">
        <p class="report-info">
          <strong>{{ clientData.client?.name }}</strong> — {{ clientData.client?.contactPerson }}
        </p>
        <table v-if="clientData.equipment?.length" class="data-table">
          <thead>
            <tr><th>Название</th><th>Серийный</th><th>Моточасы</th><th>Последняя работа</th></tr>
          </thead>
          <tbody>
            <tr v-for="e in clientData.equipment" :key="e.id">
              <td>{{ e.name }}</td>
              <td>{{ e.serialNumber }}</td>
              <td>{{ e.currentOperatingHours ?? '—' }}</td>
              <td>{{ e.lastWork ? fmtDate(e.lastWork.entryDateTime) + ' — ' + e.lastWork.workDescription : '—' }}</td>
            </tr>
          </tbody>
        </table>
        <p v-else class="empty-hint">Нет оборудования у этого клиента</p>
      </div>
    </section>

    <!-- Parts consumption -->
    <section v-if="activeTab === 'parts'" class="report-section">
      <div class="filter-bar">
        <select v-model.number="partsClientId" class="filter-select" @change="partsNomenclatureId = 0">
          <option :value="0">Все клиенты</option>
          <option v-for="c in clients" :key="c.id" :value="c.id">{{ c.name }}</option>
        </select>
        <select v-model.number="partsNomenclatureId" class="filter-select">
          <option :value="0">Все станки</option>
          <option v-for="n in machinesByClient" :key="n.id" :value="n.id">{{ n.name }} ({{ n.serialNumber ?? '' }})</option>
        </select>
        <label class="filter-label">С
          <input type="date" v-model="partsFrom" class="filter-input" />
        </label>
        <label class="filter-label">По
          <input type="date" v-model="partsTo" class="filter-input" />
        </label>
        <button class="btn btn--primary" @click="loadPartsConsumption">Загрузить</button>
      </div>

      <table v-if="partsData.length" class="data-table">
        <thead>
          <tr><th>Запчасть</th><th>Кол-во</th><th>Замен</th></tr>
        </thead>
        <tbody>
          <tr v-for="(p, i) in partsData" :key="i">
            <td>{{ p.partName }}</td>
            <td>{{ p.totalQuantity }}</td>
            <td>{{ p.replacementCount }}</td>
          </tr>
        </tbody>
      </table>
      <p v-else-if="!loading" class="empty-hint">Нажмите «Загрузить» для получения данных</p>
    </section>
  </div>
</template>

<style scoped>
.reports-page { padding: 1.5rem; }
.loading { padding: 2rem; text-align: center; color: var(--color-text-secondary); }

.tabs {
  display: flex;
  gap: 0.5rem;
  margin-bottom: 1.5rem;
  border-bottom: 2px solid var(--color-border);
  padding-bottom: 0;
}
.tab {
  padding: 0.5rem 1.25rem;
  border: none;
  background: transparent;
  cursor: pointer;
  font-size: 0.95rem;
  color: var(--color-text-secondary);
  border-bottom: 2px solid transparent;
  margin-bottom: -2px;
  transition: color 0.15s;
}
.tab:hover { color: var(--color-primary); }
.tab--active { color: var(--color-primary); border-bottom-color: var(--color-primary); font-weight: 600; }

.report-section { margin-top: 1rem; }

.filter-bar {
  display: flex;
  gap: 0.75rem;
  align-items: center;
  flex-wrap: wrap;
  padding: 0.75rem 1rem;
  background: var(--color-surface);
  border: 1px solid var(--color-border);
  border-radius: 8px;
  margin-bottom: 1.25rem;
}

.filter-label {
  display: flex;
  align-items: center;
  gap: 0.4rem;
  font-size: 0.875rem;
  color: var(--color-text-secondary);
  white-space: nowrap;
}

.filter-select {
  padding: 6px 10px;
  border: 1px solid var(--color-border);
  border-radius: 4px;
  font-size: 0.9rem;
  background: var(--color-bg);
  color: var(--color-text);
}

.filter-input {
  padding: 5px 8px;
  border: 1px solid var(--color-border);
  border-radius: 4px;
  font-size: 0.9rem;
  background: var(--color-bg);
  color: var(--color-text);
}

.filter-input--sm { width: 120px; }

.report-info { margin: 0 0 1rem; font-size: 0.95rem; color: var(--color-text-secondary); }
.empty-hint { padding: 1.5rem 0; color: var(--color-text-secondary); font-size: 0.9rem; }

h3 { margin: 1.25rem 0 0.5rem; font-size: 1rem; font-weight: 600; }

.row--warning td { background: #fffde7; }
.row--danger td { background: #fdecea; }
</style>
