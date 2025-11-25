import api from "./apiService";

export default {
  getAllTasks() {
    return api.get("/tasks");
  },

  getTaskById(id) {
    return api.get(`/tasks/${id}`);
  },

  createTask(user) {
    return api.post("/tasks", user);
  },

  updateTask(id, user) {
    return api.put(`/tasks/${id}`, user);
  },

  deleteTask(id) {
    return api.delete(`/tasks/${id}`);
  }
};

