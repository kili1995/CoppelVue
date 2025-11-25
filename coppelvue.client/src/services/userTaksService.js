import api from "./apiService";

export default {
  getAllUsersTakss() {
    return api.get("/userTaks");
  },
};

