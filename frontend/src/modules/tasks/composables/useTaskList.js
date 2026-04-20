import { ref, reactive, watch } from 'vue';
import { fetchTasks } from '@/services/tasks';

export function useTaskList() {
  const filters = reactive({ search: '', status: '', page: 1, pageSize: 10 });
  const items = ref([]);
  const totalCount = ref(0);
  const totalPages = ref(0);
  const loading = ref(false);
  const error = ref('');

  let searchTimer = null;

  async function load() {
    loading.value = true;
    error.value = '';
    try {
      const data = await fetchTasks({
        page: filters.page,
        pageSize: filters.pageSize,
        status: filters.status || undefined,
        search: filters.search || undefined
      });
      items.value = data.items;
      totalCount.value = data.totalCount;
      totalPages.value = data.totalPages;
    } catch (e) {
      error.value = e?.message || 'Failed to load tasks.';
    } finally {
      loading.value = false;
    }
  }

  watch(
    () => filters.search,
    () => {
      clearTimeout(searchTimer);
      searchTimer = setTimeout(() => {
        filters.page = 1;
        load();
      }, 300);
    }
  );

  watch(
    () => filters.status,
    () => {
      filters.page = 1;
      load();
    }
  );

  watch(() => filters.page, load);

  return { filters, items, totalCount, totalPages, loading, error, load };
}
