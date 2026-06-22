import axios from 'axios'

const request = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '/api',
  timeout: 10000,
})

request.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('access_token')
    if (token) {
      config.headers.Authorization = `Bearer ${token}`
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

request.interceptors.response.use(
  (response) => {
    return response.data
  },
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('access_token')
      localStorage.removeItem('auth_user')
      window.location.href = '/login'
    }

    const status = error.response?.status
    if (status === 502 || status === 503 || error.code === 'ECONNREFUSED' || error.message === 'Network Error') {
      throw new Error('无法连接后端服务，请先在终端运行：cd backend/src/CampusTrade.Api && dotnet run')
    }

    const msg = error.response?.data?.message ?? error.message ?? '请求失败'
    throw new Error(typeof msg === 'string' ? msg : JSON.stringify(msg))
  }
)

export default request
