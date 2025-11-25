<template>
  <div class="">
    <h1 class="text-info">USERS</h1>

    <div v-if="loading" class="loading">
    </div>

    <table class="table">
      <thead>
        <tr>
          <th>Id</th>
          <th>First Name</th>
          <th>Last Name</th>
          <th>Birthdate</th>
          <th>Email</th>
          <th>Phone Number</th>
          <th>Address</th>
          <th>Actions</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="user in users" :key="user.id">
          <td>{{ user.id }}</td>
          <td>{{ user.firstName }}</td>
          <td>{{ user.lastName }}</td>
          <td>{{ user.birthdate }}</td>
          <td>{{ user.email }}</td>
          <td>{{ user.phoneNumber }}</td>
          <td>{{ user.address }}</td>
          <td>
            <button class="btn btn-sm btn-warning me-2"
                    v-on:click="editUser(user)">
              <i class="bi bi-pencil-square"></i> Edit
            </button>

            <button class="btn btn-sm btn-danger"
                    @click="deleteUser(user.id)">
              <i class="bi bi-trash"></i> Delete
            </button>           
            <button class="btn btn-primary btn-sm" v-on:click="showUserTasks(user)">Ver tareas</button>
          </td>
        </tr>
      </tbody>
    </table>

    <div class="row">
      <div class="col-md-3">
        <button type="button" class="btn btn-primary" @click="showNewUserModal">
          Create new user
        </button>
      </div>
    </div>
  </div>

  <div class="modal fade" id="modalUser" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true" ref="userModal">
    <div class="modal-dialog" role="document">
      <div class="modal-content">
        <div class="modal-header">
          <h5 class="modal-title">Create User</h5>
          <button type="button" class="close" data-dismiss="modal" aria-label="Close">
            <span aria-hidden="true">&times;</span>
          </button>
        </div>
        <div class="modal-body">
          <form id="createUserForm">
            <div class="row form-group">
              <div class="col-md-6">
                <label for="first-name" class="col-form-label">First Name:</label>
                <input v-model="firstName" class="form-control" />
              </div>
            </div>
            <div class="row form-group">
              <div class="col-md-6">
                <label for="first-name" class="col-form-label">Last Name:</label>
                <input v-model="lastName" class="form-control" />
              </div>
            </div>
            <div class="row form-group">
              <div class="col-md-6">
                <label for="first-name" class="col-form-label">Email:</label>
                <input v-model="email" class="form-control" />
              </div>
            </div>
            <div class="row form-group">
              <div class="col-md-6">
                <label for="first-name" class="col-form-label">Birthdate:</label>
                <input type="date" v-model="birthdate" class="form-control" />
              </div>
            </div>
            <div class="row form-group">
              <div class="col-md-6">
                <label for="first-name" class="col-form-label">Phone Number:</label>
                <input v-model="phoneNumber" class="form-control" />
              </div>
            </div>
            <div class="row form-group">
              <div class="col-md-6">
                <label for="first-name" class="col-form-label">Address:</label>
                <input v-model="address" class="form-control" />
              </div>
            </div>
          </form>

        </div>
        <div class="modal-footer">
          <button type="button" class="btn btn-primary" v-on:click="saveChanges">Accept</button>
          <button type="button" class="btn btn-secondary" data-dismiss="modal" v-on:click="closeCreateUserModal">Close</button>
        </div>
      </div>
    </div>
  </div>

<div class="modal fade" id="modalUserTasks" tabindex="-1" role="dialog" aria-labelledby="modalUserTasksLabel" aria-hidden="true" ref="modalUserTasks">
  <div class="modal-dialog modal-lg" role="document">
    <div class="modal-content">
      <div class="modal-header">
        <h5 class="modal-title">Tareas asignadas a {{ selectedUser?.firstName }} {{ selectedUser?.lastName }}</h5>
        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
          <span aria-hidden="true">&times;</span>
        </button>
      </div>
      <div class="modal-body">
        <h6>Tareas asignadas:</h6>
        <ul>
          <li v-for="task in userAssignedTasks" :key="task.id">
            {{ task.title }}
            <button @click="unassignTaskFromUser(task)">Quitar</button>
          </li>
        </ul>
        <h6>Asignar nuevas tareas:</h6>
        <ul>
          <li v-for="task in assignableTasks" :key="task.id">
            {{ task.title }}
            <button @click="assignTaskToUser(task)">Asignar</button>
          </li>
        </ul>
      </div>
      <div class="modal-footer">
        <button type="button" class="btn btn-primary" v-on:click="updateUserTasks">Aceptar</button>
        <button type="button" class="btn btn-secondary" data-dismiss="modal" v-on:click="closeUserTaskModal">Cerrar</button>
      </div>
    </div>
  </div>
</div>

</template>

<script lang="js">
  import { defineComponent } from 'vue';
  import { Modal } from 'bootstrap';
  import userService from '../services/userService.js';
  import taskService from '@/services/taskService.js';

  export default defineComponent({
    data() {
      return {
        loading: false,
        users: [],
        firstName: "",
        lastName: "",
        birthdate: null,
        email: "",
        phoneNumber: "",
        address: "",
        modalInstance: null,
        isEdit: false,
        editingUser: null,
        userTasksModalInstance: null,
        userAssignedTasks: [],
        assignableTasks: [],
        allTasks: [],
        selectedUser: null,
      };
    },
    created() {
      // fetch the data when the view is created and the data is
      // already being observed
      this.fetchUsers();
this.fetchTasks();
    },
    mounted() {
      this.modalInstance = new Modal(this.$refs.userModal);
this.userTasksModalInstance = new Modal(this.$refs.modalUserTasks);
    },
    watch: {
      // call again the method if the route changes
      '$route': 'fetchUsers'
    },
    methods: {
      async fetchUsers() {
        this.loading = true;
        try {
          const { data } = await userService.getAllUsers();
          this.users = data;
        } catch (error) {
          console.error("Error al obtener usuarios:", error);
        } finally {
          this.loading = false;
        }
      },
      async fetchTasks() {
        this.loading = true;
        try {
          const { data } = await taskService.getAllTasks();
          this.allTasks = data;
        } catch (error) {
          console.error("Error al obtener tareas:", error);
        } finally {
          this.loading = false;
        }
      },      
      showNewUserModal() {
        this.modalInstance.show();
      },
      closeCreateUserModal() {
        this.firstName = "";
        this.lastName = "";
        this.email = "";
        this.address = "";
        this.phoneNumber = "";
        this.birthdate = null;
        this.isEdit = false;
        this.editingUser = null;
        this.modalInstance.hide();
      },
      async saveChanges() {
        if (!this.isEdit) {
          const user = {
            firstName: this.firstName,
            lastName: this.lastName,
            email: this.email,
            birthdate: this.birthdate,
            phoneNumber: this.phoneNumber,
            address: this.address
          };
          try {
            await userService.createUser(user);
            this.fetchUsers();
            this.modalInstance.hide();
          } catch (error) {
            console.error("Error al crear usuario:", error);
          }
        } else {
          const editUser = {
            firstName: this.firstName,
            lastName: this.lastName,
            email: this.email,
            birthdate: this.birthdate,
            phoneNumber: this.phoneNumber,
            address: this.address,
            id: this.editingUser.id
          };
          try {
            await userService.updateUser(this.editingUser.id, editUser);
            this.fetchUsers();
            this.modalInstance.hide();
          } catch (error) {
            console.error("Error al editar usuario:", error);
          }
        }       
      },
      async deleteUser(id) {
        try {
          await userService.deleteUser(id);
          this.fetchUsers();
        } catch (error) {
          console.error("Error al eliminar usuario:", error);
        }
      },
      editUser(user) {
        this.isEdit = true;
        this.editingUser = user;
        this.firstName = user.firstName;
        this.lastName = user.lastName;
        let bd = new Date(user.birthDate);
        this.birthdate = bd.toISOString().substring(0, 10);
        this.address = user.address;
        this.email = user.email;
        this.phoneNumber = user.phoneNumber;
        this.modalInstance.show();
      },
      async showUserTasks(user) {
        this.selectedUser = user;
        this.userAssignedTasks = user.assignedTasks.map(ut => ut.task);
        this.assignableTasks = this.allTasks.filter(t => !this.userAssignedTasks.some(ut => ut.id == t.id));

        // Mostrar modal
        if (!this.userTasksModalInstance) {
          this.userTasksModalInstance = new Modal(this.$refs.modalUserTasks)
        }
        this.userTasksModalInstance.show();
      },
      unassignTaskFromUser(task){
        this.userAssignedTasks = this.userAssignedTasks.filter(t => t.id != task.id);
        this.assignableTasks = this.allTasks.filter(t => !this.userAssignedTasks.some(ut => ut.id == t.id));
      },
      assignTaskToUser(task){
        this.userAssignedTasks.push(task);
        this.assignableTasks = this.allTasks.filter(t => !this.userAssignedTasks.some(ut => ut.id == t.id));
      },
      async updateUserTasks(){
        try {
          let request = {
            userId: this.selectedUser.id,
            tasks: this.userAssignedTasks
          };
          await userService.updateUserTaks(this.selectedUser.id,request);
          this.fetchUsers();
          this.fetchTasks();
          this.closeUserTaskModal();
        } catch (error) {
          console.error("Error al editar las tareas de los usuario:", error);
        }
      },
      closeUserTaskModal(){
        this.selectedUser = null;
        this.userAssignedTasks = [];
        this.assignableTasks = this.allTasks;
        this.userTasksModalInstance.hide();
      },
    },
  });
</script>

<style scoped>
</style>
