<script setup>
import { reactive, watch } from 'vue';
import { taskStatuses, statusLabels } from '@/services/tasks';

const props = defineProps({
  initial: { type: Object, default: () => ({ title: '', description: '', status: 'New' }) },
  submitting: { type: Boolean, default: false },
  submitLabel: { type: String, default: 'Save' },
  serverError: { type: String, default: '' }
});
const emit = defineEmits(['submit', 'cancel']);

const form = reactive({
  title: props.initial.title ?? '',
  description: props.initial.description ?? '',
  status: props.initial.status ?? 'New'
});

const errors = reactive({ title: '', status: '' });

watch(
  () => props.initial,
  (v) => {
    form.title = v.title ?? '';
    form.description = v.description ?? '';
    form.status = v.status ?? 'New';
  }
);

function validate() {
  errors.title = '';
  errors.status = '';
  let ok = true;

  if (!form.title.trim()) {
    errors.title = 'Title is required.';
    ok = false;
  } else if (form.title.length > 200) {
    errors.title = 'Title must be at most 200 characters.';
    ok = false;
  }

  if (!taskStatuses.includes(form.status)) {
    errors.status = 'Status is required.';
    ok = false;
  }

  if ((form.description || '').length > 2000) {
    errors.title = errors.title || 'Description must be at most 2000 characters.';
    ok = false;
  }

  return ok;
}

function onSubmit() {
  if (!validate()) return;
  emit('submit', {
    title: form.title.trim(),
    description: form.description?.trim() || null,
    status: form.status
  });
}
</script>

<template>
  <form @submit.prevent="onSubmit">
    <div class="form-row">
      <label for="title">Title</label>
      <input id="title" v-model="form.title" maxlength="200" placeholder="Short, descriptive title" />
      <div v-if="errors.title" class="form-error">{{ errors.title }}</div>
    </div>

    <div class="form-row">
      <label for="description">Description</label>
      <textarea id="description" v-model="form.description" maxlength="2000" placeholder="Optional details" />
    </div>

    <div class="form-row">
      <label for="status">Status</label>
      <select id="status" v-model="form.status">
        <option v-for="s in taskStatuses" :key="s" :value="s">{{ statusLabels[s] }}</option>
      </select>
      <div v-if="errors.status" class="form-error">{{ errors.status }}</div>
    </div>

    <div v-if="serverError" class="form-error">{{ serverError }}</div>

    <div class="form-actions">
      <button type="submit" class="btn btn-primary" :disabled="submitting">
        {{ submitting ? 'Saving…' : submitLabel }}
      </button>
      <button type="button" class="btn" @click="$emit('cancel')">Cancel</button>
    </div>
  </form>
</template>
