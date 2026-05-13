import request from '@/api/request'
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

export async function register(body: RegisterBody): Promise<void> {
  await request.post('/auth/register', body)
}

export async function login(body: LoginRequest): Promise<LoginResponse> {
  const res = await request.post<LoginResponse>('/auth/login', body)
  return res.data
}

export async function forgotPassword(body: ForgotPasswordRequest): Promise<void> {
  await request.post('/auth/forgot-password', body)
}

export async function resetPassword(body: ResetPasswordRequest): Promise<void> {
  await request.post('/auth/reset-password', body)
}

export async function changePassword(body: ChangePasswordRequest): Promise<void> {
  await request.post('/auth/change-password', body)
}
