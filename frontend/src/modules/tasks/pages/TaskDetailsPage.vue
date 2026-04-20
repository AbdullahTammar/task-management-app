<script setup>
import { onMounted, ref } from 'vue';
import { useRoute, useRouter, RouterLink } from 'vue-router';
import { fetchTask, deleteTask } from '@/services/tasks';
import StatusBadge from '@/modules/tasks/components/StatusBadge.vue';

const route = useRoute();
const router = useRouter();
const task = ref(null);
const loading = ref(true);
const error = ref('');

async function load() {
  loading.value = true;
  error.value = '';
  try {
    task.value = await fetchTask(route.params.id);
  } catch (e) {
    error.value = e.response?.status === 404 ? 'Task not found.' : 'Failed to load task.';
  } finally {
    loading.value = false;
  }
}

async function onDelete() {
  if (!window.confirm(`Delete "${task.value.title}"?`)) return;
  try {
    await deleteTask(task.value.id);
    router.push({ name: 'tasks' });
  } catch {
    alert('Failed to delete task.');
  }
}

function formatDate(value) {
  return new Date(value).toLocaleString();
}

onMounted(load);
</script>

<template>
  <section>
    <div class="toolbar">
      <h1>Task Details</h1>
      <RouterLink class="btn" :to="{ name: 'tasks' }">← Back to list</RouterLink>
    </div>

    <div class="card">
      <div v-if="loading" class="state">Loading…</div>
      <div v-else-if="error" class="state state-error">{{ error }}</div>
      <div v-else-if="task">
        <h2 style="margin-bottom: 8px;">{{ task.title }}</h2>
        <div style="margin-bottom: 16px;">
          <StatusBadge :status="task.status" />
          <span class="muted" style="margin-left: 12px;">Created {{ formatDate(task.createdAt) }}</span>
        </div>

        <div class="form-row">
          <label>Description</label>
          <p v-if="task.description" style="white-space: pre-wrap; margin: 0;">{{ task.description }}</p>
          <p v-else class="muted" style="margin: 0;">No description provided.</p>
        </div>

        <div class="form-actions">
          <RouterLink class="btn btn-primary" :to="{ name: 'task-edit', params: { id: task.id } }">Edit</RouterLink>
          <button class="btn btn-danger" @click="onDelete">Delete</button>
        </div>
      </div>
    </div>
  </section>
</template>
