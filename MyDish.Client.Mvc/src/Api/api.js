import axios from "axios";
import { userManager } from "../auth/authService";

const axiosInstance = axios.create({
  baseURL: "https://localhost:7298/api",
  headers: {
    "Content-Type": "application/json",
  },
  withCredentials: true,
});

// Request interceptor om token toe te voegen
axiosInstance.interceptors.response.use(
  response => response,
  async error => {
    const originalRequest = error.config;

    if (
      error.response &&
      error.response.status === 401 &&
      !originalRequest._retry
    ) {
      originalRequest._retry = true;
      try {
        const renewedUser = await userManager.signinSilent();
        if (renewedUser && !renewedUser.expired) {
          axios.defaults.headers.common[
            "Authorization"
          ] = `Bearer ${renewedUser.access_token}`;
          return axiosInstance(originalRequest);
        }
      } catch (e) {
        console.error("Silent renew failed", e);
        await userManager.removeUser();
        window.location.href = "/"; // of je login route
      }
    }

    return Promise.reject(error);
  }
);


export default axiosInstance;


