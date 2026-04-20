<script setup>
import { computed } from 'vue';
import { statusLabels } from '@/services/tasks';

const props = defineProps({ status: { type: String, required: true } });

const cls = computed(() => {
  if (props.status === 'New') return 'badge badge-new';
  if (props.status === 'InProgress') return 'badge badge-inprogress';
  if (props.status === 'Completed') return 'badge badge-completed';
  return 'badge';
});
</script>

<template>
  <span :class="cls">{{ statusLabels[status] || status }}</span>
</template>
