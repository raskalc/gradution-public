<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { auth, logout } from '../auth';
import { useRouter } from 'vue-router';
import { http } from '../api/client';
import type { Alert } from '../api/types';
import { themes, currentTheme } from '../theme';

const router = useRouter();
const alertCount = ref(0);

async function loadAlerts() {
  if (!auth.user) return;
  try {
    const { data } = await http.get<Alert[]>('/alerts');
    alertCount.value = data.length;
  } catch {
    alertCount.value = 0;
  }
}

function handleLogout() {
  logout();
  router.push('/login');
}

onMounted(loadAlerts);
</script>

<template>
  <header class="header">
    <div class="header__left">
      <RouterLink to="/" class="header__logo">СБШ-250МНА-32 — ТОиР</RouterLink>
      <RouterLink v-if="auth.user && alertCount > 0" to="/alerts" class="header__badge">
        {{ alertCount }}
      </RouterLink>
    </div>
    <div class="header__right">
      <select class="header__theme" :value="currentTheme" @change="currentTheme = ($event.target as HTMLSelectElement).value">
        <option v-for="t in themes" :key="t.id" :value="t.id">{{ t.label }}</option>
      </select>
      <template v-if="auth.user">
        <span class="header__email">{{ auth.user.email }}</span>
        <span class="header__roles">{{ auth.user.roles.join(', ') }}</span>
        <button class="header__logout" @click="handleLogout">Выход</button>
      </template>
    </div>
  </header>
</template>

<style scoped>
.header {
  height: var(--header-height);
  background: var(--color-header-bg);
  color: var(--color-header-text);
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 24px;
  flex-shrink: 0;
  border-bottom: var(--header-bottom-border, none);
}

.header__left {
  display: flex;
  align-items: center;
  gap: 12px;
}

.header__logo {
  color: var(--color-header-text);
  font-weight: 600;
  font-size: 1.1rem;
}

.header__logo:hover {
  text-decoration: none;
}

.header__badge {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 22px;
  height: 22px;
  padding: 0 6px;
  background: var(--color-danger);
  color: #fff;
  border-radius: 11px;
  font-size: 0.75rem;
  font-weight: 700;
  text-decoration: none;
}

.header__badge:hover {
  text-decoration: none;
  opacity: 0.9;
}

.header__right {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 0.9rem;
}

.header__theme {
  padding: 3px 6px;
  border: 1px solid var(--header-control-border, rgba(255,255,255,0.3));
  border-radius: 4px;
  background: var(--header-control-bg, rgba(255,255,255,0.15));
  color: var(--color-header-text);
  font-size: 0.8rem;
  cursor: pointer;
}

.header__theme option {
  background: var(--color-surface);
  color: var(--color-text);
}

.header__email {
  font-weight: 500;
}

.header__roles {
  opacity: 0.75;
  font-size: 0.8rem;
}

.header__logout {
  padding: 4px 12px;
  background: var(--header-control-bg, rgba(255,255,255,0.15));
  color: var(--color-header-text);
  border: 1px solid var(--header-control-border, rgba(255,255,255,0.3));
  border-radius: 4px;
  font-size: 0.85rem;
}

.header__logout:hover {
  background: var(--header-control-bg, rgba(255,255,255,0.15));
  filter: brightness(1.3);
}
</style>
