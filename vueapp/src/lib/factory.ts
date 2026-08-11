import axios, { type AxiosInstance } from 'axios';

export function createAxios(): AxiosInstance {
    const instance = axios.create({
        timeout: 10000,
        withCredentials: true, // 
    });

    instance.defaults.headers.post['Content-Type'] = 'application/json';

    instance.interceptors.response.use(
        response => response,
        async error => {
            const originalRequest = error.config;

            // Защита от рекурсии: не обрабатываем 401 на auth-эндпоинтах
            const isAuthEndpoint =
                originalRequest?.url?.includes('/refresh-token') ||
                originalRequest?.url?.includes('/validate') ||
                originalRequest?.url?.includes('/authenticate') ||
                originalRequest?.url?.includes('/user/me');

            if (error.response?.status === 401 && !isAuthEndpoint && !originalRequest._retry) {
                originalRequest._retry = true;

                try {
                    const refreshInstance = axios.create({ withCredentials: true });
                    await refreshInstance.post("/api/refresh-token");
                    // После успешного refresh повторяем оригинальный запрос
                    return instance(originalRequest);
                } catch (refreshError) {
                    return Promise.reject(refreshError);
                }
            }

            return Promise.reject(error);
        }
    );

    return instance;
}