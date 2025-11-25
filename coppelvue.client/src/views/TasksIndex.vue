<template>
  <div class="task-page">
    <h1 class="text-info">TASKS</h1>

    <div v-if="loading" class="loading">
    </div>

    <div class="table-responsive">
      <table class="table table-lg">
        <thead>
          <tr>
            <th>Id</th>
            <th>Title</th>
            <th>Description</th>
            <th>Date</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="task in tasks" :key="task.id">
            <td>{{ task.id }}</td>
            <td>{{ task.title }}</td>
            <td>{{ task.description }}</td>
            <td>{{ (new Date(task.date)).toLocaleDateString() }}</td>
            <td>{{ task.taskStatus?.description || "" }}</td>
            <td>
              <button class="btn btn-sm btn-warning me-2"
                      v-on:click="editTask(task)">
                <i class="bi bi-pencil-square"></i> Edit
              </button>

              <button class="btn btn-sm btn-danger"
                      @click="deleteTask(task.id)">
                <i class="bi bi-trash"></i> Delete
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
    <div class="row">
      <div class="col-md-3">
        <button type="button" class="btn btn-primary" @click="showNewTaskModal">
          Create new Task
        </button>
      </div>
    </div>
  </div>

  <div class="modal fade" id="modal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true" ref="modal">
    <div class="modal-dialog" role="document">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">Create Task</h5>
          <button type="button" class="close" data-dismiss="modal" aria-label="Close">
            <span aria-hidden="true">&times;</span>
          </button>
        </div>
        <div class="modal-body">
          <form id="createTaskForm">
            <div class="row form-group">
              <div class="col-md-6">
                <label for="title" class="col-form-label">Title:</label>
                <input v-model="title" class="form-control" />
              </div>
            </div>
            <div class="row form-group">
              <div class="col-md-6">
                <label for="description" class="col-form-label">Description:</label>
                <input v-model="description" class="form-control" />
              </div>
            </div>
            <div class="row form-group">
              <div class="col-md-6">
                <label for="description" class="col-form-label">Date:</label>
                <input type="date" v-model="date" class="form-control" />
              </div>
            </div>
            <div class="row form-group">
              <div class="col-md-6">
                <label for="status" class="col-form-label">Status:</label>
                <select v-model="statusId" class="form-control">
                  <option disabled value="">Select a status</option>
                  <option v-for="s in statuses" :key="s.id" :value="s.id">
                    {{ s.description }}
                  </option>
                </select>
              </div>
            </div>
          </form>

        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-primary" v-on:click="saveChanges">Accept</button>
          <button type="button" class="btn btn-secondary" data-dismiss="modal" v-on:click="closeCreateTaskModal">Close</button>
        </div>
      </div>
    </div>
  </div>

</template>

<script lang="js">
  import { defineComponent } from 'vue';
  import { Modal } from 'bootstrap';
  import taskService from '../services/taskService.js';
  import taskStatusService from '../services/taskStatusService.js';

  export default defineComponent({
    data() {
      return {
        loading: false,
        tasks: [],
        statuses: [],
        title: "",
        description: "",
        statusId: "",
        date: null,
        modalInstance: null,
        isEdit: false,
        editingTask: null,
      };
    },
    created() {
      this.fetchTasks();
      this.fetchTaskStatuses();
    },
    mounted() {
      this.modalInstance = new Modal(this.$refs.modal);
    },
    watch: {
      '$route': 'fetchTasks'
    },
    methods: {
      async fetchTasks() {
        this.loading = true;
        try {
          const { data } = await taskService.getAllTasks();
          this.tasks = data;
        } catch (error) {
          console.error("Error al obtener tareas:", error);
        } finally {
          this.loading = false;
        }
      },
      async fetchTaskStatuses() {
        this.loading = true;
        try {
          const { data } = await taskStatusService.getAllTaskStatuses();
          this.statuses = data;
        } catch (error) {
          console.error("Error al obtener estados:", error);
        } finally {
          this.loading = false;
        }
      },
      showNewTaskModal() {
        this.isEdit = false;
        this.editingTask = null;
        this.title = "";
        this.description = "";
        this.statusId = "";
        this.date = null;
        this.modalInstance.show();
      },
      closeCreateTaskModal() {
        this.title = "";
        this.description = "";
        this.statusId = null;
        this.date = null;
        this.isEdit = false;
        this.editingTask = null;
        this.modalInstance.hide();
      },
      async saveChanges() {
        if (!this.isEdit) {
          try {
            const newTask = {
              title: this.title,
              description: this.description,
              statusId: this.statusId,
              date: this.date
            };

            await taskService.createTask(newTask);
            await this.fetchTasks();
            this.closeCreateTaskModal();
          } catch (error) {
            console.error("Error al crear la tarea:", error);
          }
        } else {
          try {
            const editTask = {
              title: this.title,
              description: this.description,
              statusId: this.statusId,
              date: this.date,
              id: this.editingTask.id
            };
            await taskService.updateTask(this.editingTask.id, editTask);
            await this.fetchTasks();
            this.closeCreateTaskModal();
          } catch (error) {
            console.error("Error al editar la tarea:", error);
          }
        }
      },
      editTask(task) {
        this.editingTask = task;
        this.title = task.title;
        this.description = task.description;
        let d = new Date(task.date);
        this.date = d.toISOString().substring(0, 10);
        this.statusId = task.taskStatusId;
        this.isEdit = true;
        this.modalInstance.show();
      },
      async deleteTask(id) {
        try {
          await taskService.deleteTask(id);
          await this.fetchTasks();
        } catch (error) {
          console.error("Error al editar la tarea:", error);
        }
      }
    }
  });
</script>

<style scoped>
</style>
