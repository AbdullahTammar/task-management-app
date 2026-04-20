import { createRouter, createWebHistory } from 'vue-router';
import { isAuthenticated } from '@/modules/auth/session';

const routes = [
  {
    path: '/login',
    name: 'login',
    component: () => import('@/modules/auth/pages/LoginPage.vue'),
    meta: { requiresAuth: false }
  },
  {
    path: '/',
    redirect: { name: 'tasks' }
  },
  {
    path: '/tasks',
    name: 'tasks',
    component: () => import('@/modules/tasks/pages/TaskListPage.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/tasks/new',
    name: 'task-create',
    component: () => import('@/modules/tasks/pages/TaskCreatePage.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/tasks/:id',
    name: 'task-details',
    component: () => import('@/modules/tasks/pages/TaskDetailsPage.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: '/tasks/:id/edit',
    name: 'task-edit',
    component: () => import('@/modules/tasks/pages/TaskEditPage.vue'),
    meta: { requiresAuth: true }
  },
  { path: '/:pathMatch(.*)*', redirect: { name: 'tasks' } }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

router.beforeEach((to) => {
  const authed = isAuthenticated();
  if (to.meta.requiresAuth && !authed) return { name: 'login' };
  if (to.name === 'login' && authed) return { name: 'tasks' };
  return true;
});

export default router;
