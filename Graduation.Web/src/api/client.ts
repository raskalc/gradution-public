import axios from 'axios';
import { router } from '../router';
import type { ApiResponse } from './types';

export const http = axios.create({
  baseURL: '/api',
});

http.interceptors.response.use(
  (response) => {
    // Unwrap ApiResponse envelope: return the inner data
    const apiResponse = response.data as ApiResponse<unknown>;
    if (apiResponse && typeof apiResponse === 'object' && 'success' in apiResponse) {
      if (apiResponse.success) {
        response.data = apiResponse.data;
      } else {
        const error = new Error(apiResponse.errors?.join('; ') || apiResponse.message || 'Request failed');
        (error as any).response = { data: apiResponse, status: response.status };
        return Promise.reject(error);
      }
    }
    return response;
  },
  (error) => {
    if (error.response?.status === 401 && router.currentRoute.value.path !== '/login') {
      router.push('/login');
    }
    return Promise.reject(error);
  },
);
