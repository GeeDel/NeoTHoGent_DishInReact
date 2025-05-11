import axios from "axios";

const axiosInstance = axios.create({
  baseURL: "https://localhost:7298/api",
  headers: {
    "Content-Type": "application/json",
  },
  withCredentials: true, // If you need to send cookies/session info
});


export default axiosInstance;


