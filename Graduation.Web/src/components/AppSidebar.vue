<script setup lang="ts">
import { isClient } from '../auth'

const adminLinks = [
  { to: '/', label: 'Дашборд' },
  { to: '/clients', label: 'Клиенты' },
  { to: '/sites', label: 'Объекты' },
  { to: '/nomenclature', label: 'Номенклатура' },
  { to: '/sales', label: 'Продажи' },
  { to: '/maintenance-kinds', label: 'Виды ТО' },
  { to: '/maintenance', label: 'Плановое ТО' },
  { to: '/repairs', label: 'Ремонты' },
  { to: '/journal', label: 'Журнал' },
  { to: '/part-replacements', label: 'Замены деталей' },
  { to: '/reports', label: 'Отчёты' },
  { to: '/alerts', label: 'Предупреждения' },
  { to: '/users', label: 'Учётные записи' },
]

const clientLinks = [
  { to: '/cabinet', label: 'Обзор' },
  { to: '/cabinet/equipment', label: 'Моё оборудование' },
  { to: '/cabinet/requests', label: 'Мои заявки' },
]
</script>

<template>
  <aside class="sidebar">
    <nav>
      <RouterLink
        v-for="link in (isClient() ? clientLinks : adminLinks)"
        :key="link.to"
        :to="link.to"
        class="sidebar__link"
        active-class="sidebar__link--active"
      >
        {{ link.label }}
      </RouterLink>
    </nav>
  </aside>
</template>

<style scoped>
.sidebar {
  width: var(--sidebar-width);
  background: var(--color-surface);
  border-right: 1px solid var(--color-border);
  padding: 16px 0;
  flex-shrink: 0;
  overflow-y: auto;
}

.sidebar__link {
  display: block;
  padding: 10px 24px;
  color: var(--color-text);
  transition: background 0.15s;
}

.sidebar__link:hover {
  background: var(--color-bg);
  text-decoration: none;
}

.sidebar__link--active {
  color: var(--color-primary);
  font-weight: 600;
  border-left: 3px solid var(--color-primary);
}
</style>
