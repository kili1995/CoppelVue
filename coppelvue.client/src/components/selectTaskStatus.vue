<template>
  <div class="form-group">
    <label for="task-status">Estado de la tarea:</label>
    <select id="task-status"
            class="form-select"
            v-model="selectedStatus">
      <option disabled value="">-- Selecciona un estado --</option>
      <option v-for="status in taskStatuses"
              :key="status.id"
              :value="status.id">
        {{ status.description }}
      </option>
    </select>
  </div>
</template>

<script>
import { defineComponent } from "vue";
import taskStatusService from '../services/taskStatusService';

export default defineComponent({
  data() {
    return {
      selectedStatus: "", // aquí se guarda el estado elegido
      taskStatuses: []
    };
  },
  mounted(){
    this.fetchStatuses();
  },
  methods: {
    async fetchStatuses() {
      try {
        const { data } = await taskStatusService.getAllTaskStatuses();
        this.taskStatuses = data;
      } catch (err) {
        console.error("Error al cargar los estados:", err);
      }
    }
  }
});

</script>
