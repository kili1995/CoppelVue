// src/services/api.js
import axios from "axios";

const api = axios.create({
  baseURL: "https://localhost:7200/api",
  timeout: 10000
});


api.interceptors.response.use(
  response => response,
  error => {
    console.error("Error en la llamada:", error);
    throw error;
  }
);

export default api;

