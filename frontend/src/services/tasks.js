import http from './http';

export const taskStatuses = ['New', 'InProgress', 'Completed'];

export const statusLabels = {
  New: 'New',
  InProgress: 'In Progress',
  Completed: 'Completed'
};

export function fetchTasks({ page = 1, pageSize = 10, status, search } = {}) {
  const params = { page, pageSize };
  if (status) params.status = status;
  if (search) params.search = search;
  return http.get('/tasks', { params }).then((r) => r.data);
}

export function fetchTask(id) {
  return http.get(`/tasks/${id}`).then((r) => r.data);
}

export function createTask(payload) {
  return http.post('/tasks', payload).then((r) => r.data);
}

export function updateTask(id, payload) {
  return http.put(`/tasks/${id}`, payload).then((r) => r.data);
}

export function deleteTask(id) {
  return http.delete(`/tasks/${id}`);
}
