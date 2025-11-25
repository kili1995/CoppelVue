<script setup>
  import HeaderComponent from './components/HeaderComponent.vue';
  import { RouterView } from 'vue-router'
</script>

<template>
  <div id="app">
    <HeaderComponent />

    <main class="container-fluid mt-4">
      <RouterView />
    </main>
  </div>  
</template>

<style scoped>
  html, body, #app {
    margin: 0;
    padding: 0;
    height: 100%;
    width: 100%;
  }

  /* Para asegurar que el encabezado ocupe todo el ancho */
  .navbar {
    width: 100%;
    border-radius: 0;
  }
</style>
