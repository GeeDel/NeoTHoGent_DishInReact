import axios from "axios";
import { identityConfig } from '../auth/config';

export const getAccessToken = async () => {
  try {
    const params = new URLSearchParams();
    params.append('client_id', identityConfig.client_id);
    params.append('client_secret', identityConfig.client_secret);
    params.append('grant_type', identityConfig.grant_type);
    params.append('scope', identityConfig.scope);

    const response = await axios.post(
      `${identityConfig.authority}/connect/token`,
      params,
      {
        headers: {
          'Content-Type': 'application/x-www-form-urlencoded'
        }
      }
    );

    return response.data.access_token;
  } catch (error) {
    console.error('Error fetching access token:', error);
    throw error;
  }
};
// tot hier bijgevoegd
// origineel
const axiosInstance = axios.create({
  baseURL: "https://localhost:7298/api",
  headers: {
    "Content-Type": "application/json",
  },
  withCredentials: true, // If you need to send cookies/session info
});

// Vanaf hiet bijgevoegd
// Request interceptor om token toe te voegen
axiosInstance.interceptors.request.use(async (config) => {
  const token = await getAccessToken();
  config.headers.Authorization = `Bearer ${token}`;
  return config;
});



export default axiosInstance;


