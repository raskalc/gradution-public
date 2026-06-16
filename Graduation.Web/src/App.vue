<script setup lang="ts">
import { auth } from './auth';
import AppHeader from './components/AppHeader.vue';
import AppSidebar from './components/AppSidebar.vue';
import ToastContainer from './components/ToastContainer.vue';
</script>

<template>
  <div class="app">
    <AppHeader />
    <div v-if="auth.user" class="app__body">
      <AppSidebar />
      <main class="app__content">
        <RouterView />
      </main>
    </div>
    <RouterView v-else />
    <ToastContainer />
  </div>
</template>

<style scoped>
.app {
  display: flex;
  flex-direction: column;
  min-height: 100vh;
}

.app__body {
  display: flex;
  flex: 1;
}

.app__content {
  flex: 1;
  padding: 24px;
  overflow-y: auto;
}
</style>
