import axios, { type AxiosRequestConfig } from 'axios'

const http = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Token automatisch toevoegen
http.interceptors.request.use((config) => {
    const publicEndpoints = [
    '/auth/login',
    '/auth/register',
    '/auth/employee/register'
  ]

  const isPublic = publicEndpoints.some(endpoint =>
    config.url?.startsWith(endpoint)
  )

  const user = localStorage.getItem('user')
  if (user) {
    const token = JSON.parse(user).token
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
  }
  return config
})

// ---------- Helper methods ----------

const get = <T>(endpoint: string, config?: AxiosRequestConfig) =>
  http.get<T>(endpoint, config)

const post = <T>(endpoint: string, data?: any, config?: AxiosRequestConfig) =>
  http.post<T>(endpoint, data, config)

const put = <T>(endpoint: string, data?: any, config?: AxiosRequestConfig) =>
  http.put<T>(endpoint, data, config)

const del = <T>(endpoint: string, config?: AxiosRequestConfig) =>
  http.delete<T>(endpoint, config)

const patch = <T>(endpoint: string, data?: any, config?: AxiosRequestConfig) =>
  http.patch<T>(endpoint, data, config)

export default {
  get,
  post,
  put,
  del,
  patch
}
