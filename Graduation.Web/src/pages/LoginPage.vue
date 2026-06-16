<script setup lang="ts">
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { login, isClient } from '../auth';
import { AxiosError } from 'axios';

const router = useRouter();
const email = ref('');
const password = ref('');
const error = ref('');
const loading = ref(false);

async function handleLogin() {
  error.value = '';
  loading.value = true;
  try {
    await login({ email: email.value, password: password.value });
    router.push(isClient() ? '/cabinet' : '/');
  } catch (e) {
    if (e instanceof AxiosError && e.response) {
      error.value = 'Неверный логин или пароль';
    } else {
      error.value = 'Ошибка соединения с сервером';
    }
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <div class="login">
    <form class="login__form" @submit.prevent="handleLogin">
      <h1>Вход в систему</h1>

      <label class="login__field">
        <span>Email</span>
        <input v-model="email" type="email" required />
      </label>

      <label class="login__field">
        <span>Пароль</span>
        <input v-model="password" type="password" required />
      </label>

      <p v-if="error" class="login__error">{{ error }}</p>

      <button type="submit" class="login__btn" :disabled="loading">
        {{ loading ? 'Вход...' : 'Войти' }}
      </button>
    </form>
  </div>
</template>

<style scoped>
.login {
  display: flex;
  justify-content: center;
  padding-top: 64px;
}

.login__form {
  background: var(--color-surface);
  padding: 32px;
  border-radius: 8px;
  width: 360px;
  display: flex;
  flex-direction: column;
  gap: 16px;
  border: 1px solid var(--color-border);
}

.login__field {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.login__field input {
  padding: 8px 12px;
  border: 1px solid var(--color-border);
  border-radius: 4px;
}

.login__error {
  color: var(--color-danger);
  font-size: 0.9rem;
}

.login__btn {
  padding: 10px;
  background: var(--color-primary);
  color: #fff;
  border: none;
  border-radius: 4px;
  font-weight: 600;
}

.login__btn:hover {
  background: var(--color-primary-hover);
}

.login__btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>
