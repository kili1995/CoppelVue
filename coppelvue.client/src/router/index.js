import { createRouter, createWebHistory } from 'vue-router';
import Tasks from '../views/TasksIndex.vue';
import Users from '../views/UserIndex.vue';

const routes = [
  { path: '/', redirect: '/users' },
  { path: '/tasks', component: Tasks },
  { path: '/users', component: Users },
];

const router = createRouter({
  history: createWebHistory(),
  routes,
});

export default router;

