import axios from "axios";
import { userManager } from "../auth/authService";

const axiosInstance = axios.create({
  baseURL: "https://localhost:7298/api",
  headers: {
    "Content-Type": "application/json",
  },
  withCredentials: true,
});

// Voeg token toe aan alle uitgaande requests
axiosInstance.interceptors.request.use(function (config) {
  return userManager.getUser().then(function (user) {
    if (user && !user.expired) {
      config.headers.Authorization = "Bearer " + user.access_token;
    }
    return config;
  });
});

// Bij 401: probeer silent renew en retry
axiosInstance.interceptors.response.use(
  function (response) {
    return response;
  },
  function (error) {
    const originalRequest = error.config;

    if (
      error.response &&
      error.response.status === 401 &&
      !originalRequest._retry
    ) {
      originalRequest._retry = true;

      return userManager.signinSilent().then(function (renewedUser) {
        if (renewedUser && !renewedUser.expired) {
          originalRequest.headers.Authorization =
            "Bearer " + renewedUser.access_token;
          return axiosInstance(originalRequest);
        }
      }).catch(function (err) {
        console.error("Silent renew failed", err);
        userManager.removeUser();
        window.location.href = "/";
        return Promise.reject(err);
      });
    }

    return Promise.reject(error);
  }
);

export default axiosInstance;
