<script setup>
import { useRouter } from 'vue-router';
import { getSession, clearSession } from '@/modules/auth/session';

const router = useRouter();
const session = getSession();

function logout() {
  clearSession();
  router.push({ name: 'login' });
}
</script>

<template>
  <header class="app-header">
    <div class="brand">Task Management</div>
    <div class="user">
      <span v-if="session">Signed in as <strong>{{ session.username }}</strong></span>
      <button class="btn btn-ghost" @click="logout">Log out</button>
    </div>
  </header>
</template>
