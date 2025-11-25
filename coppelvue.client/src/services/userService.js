import api from "./apiService";

export default {
  getAllUsers() {
    return api.get("/users");
  },

  getUserById(id) {
    return api.get(`/users/${id}`);
  },

  createUser(user) {
    return api.post("/users", user);
  },

  updateUser(id, user) {
    return api.put(`/users/${id}`, user);
  },

  deleteUser(id) {
    return api.delete(`/users/${id}`);
  },

  updateUserTaks(id, request){
    return api.put(`/users/${id}/updateTasks`, request)
  }
};

