<script setup>
import { onMounted, ref } from 'vue';
import { useRoute, useRouter, RouterLink } from 'vue-router';
import { fetchTask, updateTask } from '@/services/tasks';
import TaskForm from '@/modules/tasks/components/TaskForm.vue';

const route = useRoute();
const router = useRouter();
const initial = ref(null);
const loading = ref(true);
const loadError = ref('');
const submitting = ref(false);
const serverError = ref('');

async function load() {
  loading.value = true;
  loadError.value = '';
  try {
    initial.value = await fetchTask(route.params.id);
  } catch (e) {
    loadError.value = e.response?.status === 404 ? 'Task not found.' : 'Failed to load task.';
  } finally {
    loading.value = false;
  }
}

async function onSubmit(payload) {
  submitting.value = true;
  serverError.value = '';
  try {
    await updateTask(route.params.id, payload);
    router.push({ name: 'task-details', params: { id: route.params.id } });
  } catch (e) {
    serverError.value = e.response?.data?.title || 'Failed to update task.';
  } finally {
    submitting.value = false;
  }
}

onMounted(load);
</script>

<template>
  <section>
    <div class="toolbar">
      <h1>Edit Task</h1>
      <RouterLink class="btn" :to="{ name: 'tasks' }">← Back to list</RouterLink>
    </div>

    <div class="card">
      <div v-if="loading" class="state">Loading…</div>
      <div v-else-if="loadError" class="state state-error">{{ loadError }}</div>
      <TaskForm
        v-else
        :initial="initial"
        :submitting="submitting"
        :server-error="serverError"
        submit-label="Save changes"
        @submit="onSubmit"
        @cancel="router.push({ name: 'tasks' })"
      />
    </div>
  </section>
</template>
