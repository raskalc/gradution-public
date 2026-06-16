<script setup lang="ts">
import { toast } from '../composables/toast'
</script>

<template>
  <div class="toast-container">
    <transition-group name="toast">
      <div
        v-for="t in toast.state.toasts"
        :key="t.id"
        class="toast"
        :class="[`toast--${t.type}`, { 'toast--expandable': t.type === 'error' && t.details?.length, 'toast--expanded': toast.state.expandedId === t.id }]"
        @click="t.type === 'error' && t.details?.length ? toast.toggle(t.id) : toast.remove(t.id)"
      >
        <div class="toast__body">
          <span class="toast__message">{{ t.message }}</span>
          <span v-if="t.type === 'error' && t.details?.length" class="toast__hint">
            {{ toast.state.expandedId === t.id ? '▲ скрыть' : '▼ подробнее' }}
          </span>
          <button class="toast__close" @click.stop="toast.remove(t.id)">×</button>
        </div>
        <ul v-if="t.type === 'error' && t.details?.length && toast.state.expandedId === t.id" class="toast__details">
          <li v-for="(d, i) in t.details" :key="i">{{ d }}</li>
        </ul>
      </div>
    </transition-group>
  </div>
</template>

<style scoped>
.toast-container {
  position: fixed;
  bottom: 24px;
  right: 24px;
  z-index: 9999;
  display: flex;
  flex-direction: column;
  gap: 8px;
  pointer-events: none;
}

.toast {
  pointer-events: auto;
  padding: 12px 16px;
  border-radius: 8px;
  font-size: 0.9rem;
  font-weight: 500;
  color: #fff;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  max-width: 380px;
  word-break: break-word;
  backdrop-filter: blur(4px);
  transition: max-width 0.2s;
}

.toast--success { background: var(--color-success); }
.toast--error   { background: var(--color-danger); }
.toast--warning { background: #f9a825; color: #212121; }
.toast--info    { background: var(--color-primary); }

.toast--expandable { cursor: pointer; }

.toast__body {
  display: flex;
  align-items: center;
  gap: 8px;
}

.toast__message { flex: 1; }

.toast__hint {
  font-size: 0.75rem;
  opacity: 0.85;
  white-space: nowrap;
}

.toast__close {
  background: none;
  border: none;
  color: inherit;
  font-size: 1.1rem;
  line-height: 1;
  padding: 0 2px;
  cursor: pointer;
  opacity: 0.75;
  flex-shrink: 0;
}
.toast__close:hover { opacity: 1; }

.toast__details {
  margin: 8px 0 0;
  padding: 8px 0 0 16px;
  border-top: 1px solid rgba(255, 255, 255, 0.25);
  list-style: disc;
  font-size: 0.82rem;
  font-weight: 400;
  opacity: 0.95;
  display: flex;
  flex-direction: column;
  gap: 3px;
}

.toast-enter-active,
.toast-leave-active {
  transition: all 0.3s ease;
}
.toast-enter-from,
.toast-leave-to {
  opacity: 0;
  transform: translateX(100%);
}
</style>
