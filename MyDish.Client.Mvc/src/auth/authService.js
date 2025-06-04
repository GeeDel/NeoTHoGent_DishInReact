// deepseek
import axios from 'axios';
import { identityConfig } from './config';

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

export const authApi = axios.create({
  baseURL: 'https://localhost:7298',
  withCredentials: true, // Verstuurt cookies
  headers: {
    'Content-Type': 'application/json'
  }
});

// Request interceptor om token toe te voegen
authApi.interceptors.request.use(async (config) => {
  const token = await getAccessToken();
  config.headers.Authorization = `Bearer ${token}`;
  return config;
});