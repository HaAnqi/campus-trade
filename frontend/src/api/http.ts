import axios from 'axios'

/** 与后端联调：通过 VITE_API_BASE_URL 指向 Web API 根路径（含 /api 前缀） */
export const http = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '/api',
  timeout: 15000,
})

http.interceptors.request.use((config) => {
  const token = localStorage.getItem('access_token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

http.interceptors.response.use(
  (res) => res,
  (err) => {
    if (axios.isAxiosError(err) && err.response?.status === 401) {
      localStorage.removeItem('access_token')
      localStorage.removeItem('auth_user')
    }
    const status = err.response?.status
    if (status === 502 || status === 503 || err.code === 'ECONNREFUSED' || err.message === 'Network Error') {
      return Promise.reject(new Error('无法连接后端服务，请先在终端运行：cd backend/src/CampusTrade.Api && dotnet run'))
    }
    const msg = err.response?.data?.message ?? err.message ?? '请求失败'
    return Promise.reject(new Error(typeof msg === 'string' ? msg : JSON.stringify(msg)))
  },
)
