import { reactive, readonly } from 'vue';

export interface Toast {
  id: number;
  message: string;
  type: 'success' | 'error' | 'warning' | 'info';
  duration: number;
  details?: string[];
}

const state = reactive<{ toasts: Toast[]; expandedId: number | null }>({
  toasts: [],
  expandedId: null,
});

let nextId = 1;

function push(message: string, type: Toast['type'] = 'info', duration = 4000, details?: string[]) {
  const id = nextId++;
  state.toasts.push({ id, message, type, duration, details });
  setTimeout(() => remove(id), duration);
}

function remove(id: number) {
  const idx = state.toasts.findIndex(t => t.id === id);
  if (idx !== -1) state.toasts.splice(idx, 1);
  if (state.expandedId === id) state.expandedId = null;
}

function toggle(id: number) {
  state.expandedId = state.expandedId === id ? null : id;
}

function fromError(e: unknown, fallback: string, duration?: number) {
  const data = (e as any)?.response?.data;
  const msg: string = data?.message || fallback;
  const details: string[] | undefined = Array.isArray(data?.errors) && data.errors.length ? data.errors : undefined;
  push(msg, 'error', duration, details);
}

export const toast = {
  success: (msg: string, duration?: number) => push(msg, 'success', duration),
  error: (msg: string, details?: string[], duration?: number) => push(msg, 'error', duration, details),
  warning: (msg: string, duration?: number) => push(msg, 'warning', duration),
  info: (msg: string, duration?: number) => push(msg, 'info', duration),
  fromError,
  remove,
  toggle,
  state: readonly(state),
};
