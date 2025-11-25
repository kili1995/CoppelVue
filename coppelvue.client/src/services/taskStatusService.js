import api from "./apiService";

export default {
  getAllTaskStatuses() {
    return api.get("/taskStatuses");
  }
};

