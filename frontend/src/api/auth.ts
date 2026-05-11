import { http } from '@/api/http'
import type {
  ChangePasswordRequest,
  ForgotPasswordRequest,
  LoginRequest,
  LoginResponse,
  ResetPasswordRequest,
} from '@/types/auth'

export type RegisterBody = {
  username: string
  password: string
  studentId: string
  email?: string
}

function useAuthMock(): boolean {
  return import.meta.env.VITE_AUTH_MOCK === 'true'
}

function delay(ms: number) {
  return new Promise((r) => setTimeout(r, ms))
}

export async function register(body: RegisterBody): Promise<void> {
  if (useAuthMock()) {
    await delay(400)
    return
  }
  await http.post('/auth/register', body)
}

/** POST /api/auth/login：请求体为 { username, password } 或 { studentId, password } */
export async function login(body: LoginRequest): Promise<LoginResponse> {
  if (useAuthMock()) {
    await delay(280)
    return {
      token: 'dev-mock-jwt',
      user: {
        userId: 1,
        username: 'username' in body ? body.username : 'user',
        studentId: 'studentId' in body ? body.studentId : '',
        role: 'User',
      },
    }
  }
  const { data } = await http.post<LoginResponse>('/auth/login', body)
  return data
}

export async function forgotPassword(body: ForgotPasswordRequest): Promise<void> {
  if (useAuthMock()) {
    await delay(400)
    return
  }
  await http.post('/auth/forgot-password', body)
}

export async function resetPassword(body: ResetPasswordRequest): Promise<void> {
  if (useAuthMock()) {
    await delay(400)
    return
  }
  await http.post('/auth/reset-password', body)
}

export async function changePassword(body: ChangePasswordRequest): Promise<void> {
  if (useAuthMock()) {
    await delay(400)
    return
  }
  await http.post('/auth/change-password', body)
}
