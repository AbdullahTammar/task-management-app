<script setup>
import { useRoute, RouterView } from 'vue-router';
import AppHeader from '@/components/AppHeader.vue';

const route = useRoute();
</script>

<template>
  <div class="app-shell">
    <AppHeader v-if="route.meta.requiresAuth" />
    <main class="app-main">
      <RouterView />
    </main>
  </div>
</template>
