import { ref, watchEffect } from 'vue';

export interface ThemeDefinition {
  id: string;
  label: string;
}

export const themes: ThemeDefinition[] = [
  { id: 'light', label: 'Светлая' },
  { id: 'dark', label: 'Тёмная' },
  { id: 'skeet', label: 'Skeet' },
  { id: 'meme', label: 'Мемная' },
  { id: 'striped', label: 'Полосатая' },
];

const STORAGE_KEY = 'app_theme';

const saved = localStorage.getItem(STORAGE_KEY);
export const currentTheme = ref(saved && themes.some(t => t.id === saved) ? saved : 'light');

watchEffect(() => {
  document.documentElement.setAttribute('data-theme', currentTheme.value);
  localStorage.setItem(STORAGE_KEY, currentTheme.value);
});
