<template>
  <nav class="navbar navbar-expand-lg navbar-dark bg-dark fixed-top">
    <div class="container-fluid">
      <a class="navbar-brand" href="#">MyApp</a>

      <button class="navbar-toggler"
              type="button"
              data-bs-toggle="collapse"
              data-bs-target="#navbarNav"
              aria-controls="navbarNav"
              aria-expanded="false"
              aria-label="Toggle navigation">
        <span class="navbar-toggler-icon"></span>
      </button>

      <div class="collapse navbar-collapse" id="navbarNav">
        <ul class="navbar-nav me-auto">
          <li class="nav-item">
            <RouterLink to="/tasks"
                        class="nav-link"
                        :class="{ active: $route.path === '/tasks' }">
              Tasks
            </RouterLink>
          </li>
          <li class="nav-item">
            <RouterLink to="/users"
                        class="nav-link"
                        :class="{ active: $route.path === '/users' }">
              Users
            </RouterLink>
          </li>
        </ul>
      </div>
    </div>
  </nav>
</template>

<script setup>
import { RouterLink, useRoute } from 'vue-router'
const $route = useRoute()
</script>

<style scoped>
  .nav-link.active {
    font-weight: bold;
    color: #0dcaf0 !important;
    border-bottom: 2px solid #0dcaf0;
  }

  .navbar {
    width: 100%;
    z-index: 1000;
  }

</style>
