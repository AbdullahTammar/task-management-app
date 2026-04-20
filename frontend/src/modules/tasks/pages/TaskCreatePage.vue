<script setup>
import { ref } from 'vue';
import { useRouter, RouterLink } from 'vue-router';
import { createTask } from '@/services/tasks';
import TaskForm from '@/modules/tasks/components/TaskForm.vue';

const router = useRouter();
const submitting = ref(false);
const serverError = ref('');

async function onSubmit(payload) {
  submitting.value = true;
  serverError.value = '';
  try {
    const created = await createTask(payload);
    router.push({ name: 'task-details', params: { id: created.id } });
  } catch (e) {
    serverError.value = e.response?.data?.title || 'Failed to create task.';
  } finally {
    submitting.value = false;
  }
}
</script>

<template>
  <section>
    <div class="toolbar">
      <h1>New Task</h1>
      <RouterLink class="btn" :to="{ name: 'tasks' }">← Back to list</RouterLink>
    </div>
    <div class="card">
      <TaskForm
        :submitting="submitting"
        :server-error="serverError"
        submit-label="Create task"
        @submit="onSubmit"
        @cancel="router.push({ name: 'tasks' })"
      />
    </div>
  </section>
</template>
