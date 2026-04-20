<script setup>
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { signIn } from '@/modules/auth/session';

const router = useRouter();
const username = ref('');
const password = ref('');
const error = ref('');
const submitting = ref(false);

async function onSubmit() {
  error.value = '';
  submitting.value = true;
  const session = signIn(username.value.trim(), password.value);
  submitting.value = false;
  if (!session) {
    error.value = 'Invalid username or password.';
    return;
  }
  router.push({ name: 'tasks' });
}
</script>

<template>
  <div class="login-shell">
    <div class="card login-card">
      <h1>Sign in</h1>
      <p class="muted" style="margin-bottom: 20px;">Task Management Console</p>

      <form @submit.prevent="onSubmit">
        <div class="form-row">
          <label for="username">Username</label>
          <input id="username" v-model="username" autocomplete="username" required />
        </div>

        <div class="form-row">
          <label for="password">Password</label>
          <input id="password" v-model="password" type="password" autocomplete="current-password" required />
        </div>

        <div v-if="error" class="form-error" role="alert">{{ error }}</div>

        <button type="submit" class="btn btn-primary" :disabled="submitting" style="width: 100%; margin-top: 8px;">
          {{ submitting ? 'Signing in…' : 'Sign in' }}
        </button>

        <p class="muted" style="font-size: 12px; margin-top: 16px; text-align: center;">
          Demo credentials: <strong>admin</strong> / <strong>123456</strong>
        </p>
      </form>
    </div>
  </div>
</template>
