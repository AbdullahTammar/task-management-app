<script setup>
import { onMounted } from 'vue';
import { RouterLink, useRouter } from 'vue-router';
import { useTaskList } from '@/modules/tasks/composables/useTaskList';
import { deleteTask, taskStatuses, statusLabels } from '@/services/tasks';
import StatusBadge from '@/modules/tasks/components/StatusBadge.vue';

const router = useRouter();
const { filters, items, totalCount, totalPages, loading, error, load } = useTaskList();

onMounted(load);

async function onDelete(task) {
  const ok = window.confirm(`Delete "${task.title}"? This cannot be undone.`);
  if (!ok) return;
  try {
    await deleteTask(task.id);
    if (items.value.length === 1 && filters.page > 1) filters.page -= 1;
    else await load();
  } catch (e) {
    alert('Failed to delete task.');
  }
}

function formatDate(value) {
  return new Date(value).toLocaleString();
}

function goPrev() {
  if (filters.page > 1) filters.page -= 1;
}
function goNext() {
  if (filters.page < totalPages.value) filters.page += 1;
}
</script>

<template>
  <section>
    <div class="toolbar">
      <h1>Tasks</h1>
      <RouterLink class="btn btn-primary" :to="{ name: 'task-create' }">+ New Task</RouterLink>
    </div>

    <div class="card">
      <div class="toolbar">
        <div class="filters">
          <input v-model="filters.search" placeholder="Search by title…" />
          <select v-model="filters.status">
            <option value="">All statuses</option>
            <option v-for="s in taskStatuses" :key="s" :value="s">{{ statusLabels[s] }}</option>
          </select>
        </div>
        <div class="muted">{{ totalCount }} total</div>
      </div>

      <div v-if="loading" class="state">Loading tasks…</div>
      <div v-else-if="error" class="state state-error">{{ error }}</div>
      <div v-else-if="items.length === 0" class="state">No tasks match your filters.</div>

      <table v-else class="table">
        <thead>
          <tr>
            <th>Title</th>
            <th>Status</th>
            <th>Created</th>
            <th style="width: 220px;"></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="task in items" :key="task.id">
            <td>
              <RouterLink :to="{ name: 'task-details', params: { id: task.id } }">
                {{ task.title }}
              </RouterLink>
            </td>
            <td><StatusBadge :status="task.status" /></td>
            <td class="muted">{{ formatDate(task.createdAt) }}</td>
            <td>
              <div class="row-actions">
                <button class="btn" @click="router.push({ name: 'task-edit', params: { id: task.id } })">Edit</button>
                <button class="btn btn-danger" @click="onDelete(task)">Delete</button>
              </div>
            </td>
          </tr>
        </tbody>
      </table>

      <div v-if="totalPages > 1" class="pagination">
        <button class="btn" :disabled="filters.page <= 1" @click="goPrev">Previous</button>
        <span>Page {{ filters.page }} of {{ totalPages }}</span>
        <button class="btn" :disabled="filters.page >= totalPages" @click="goNext">Next</button>
      </div>
    </div>
  </section>
</template>
