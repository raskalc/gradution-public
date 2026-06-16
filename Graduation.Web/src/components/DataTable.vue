<script setup lang="ts">
export interface Column {
  key: string;
  label: string;
  format?: (value: unknown, row: Record<string, unknown>) => string;
}

defineProps<{
  columns: Column[];
  rows: Record<string, unknown>[];
}>();

defineEmits<{
  edit: [row: Record<string, unknown>];
  delete: [row: Record<string, unknown>];
}>();

function cellValue(col: Column, row: Record<string, unknown>): string {
  const val = row[col.key];
  if (col.format) return col.format(val, row);
  if (val === null || val === undefined) return '';
  return String(val);
}
</script>

<template>
  <div class="table-wrap">
    <table class="table">
      <thead>
        <tr>
          <th v-for="col in columns" :key="col.key">{{ col.label }}</th>
          <th v-if="$slots.actions" class="table__actions-header"></th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="(row, i) in rows" :key="i">
          <td v-for="col in columns" :key="col.key">{{ cellValue(col, row) }}</td>
          <td v-if="$slots.actions" class="table__actions">
            <slot name="actions" :row="row" />
          </td>
        </tr>
        <tr v-if="rows.length === 0">
          <td :colspan="columns.length + ($slots.actions ? 1 : 0)" class="table__empty">
            Нет данных
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrap {
  overflow-x: auto;
}

.table {
  width: 100%;
  border-collapse: collapse;
  background: var(--color-surface);
  border-radius: 8px;
  overflow: hidden;
}

.table th,
.table td {
  padding: 10px 16px;
  text-align: left;
  border-bottom: 1px solid var(--color-border);
}

.table th {
  background: var(--color-bg);
  font-weight: 600;
  font-size: 0.85rem;
  color: var(--color-text-secondary);
  text-transform: uppercase;
  letter-spacing: 0.03em;
}

.table__actions-header {
  width: 1%;
  white-space: nowrap;
}

.table__actions {
  white-space: nowrap;
}

.table__empty {
  text-align: center;
  color: var(--color-text-secondary);
  padding: 32px;
}
</style>
