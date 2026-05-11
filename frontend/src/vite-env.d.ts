/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_API_BASE_URL: string
  /** 开发时无后端则设为 true，登录/密码相关接口走本地模拟 */
  readonly VITE_AUTH_MOCK: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
