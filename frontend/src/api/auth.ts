import request from '@/api/request'
import type {
  AuthUser,
  ChangePasswordRequest,
  ForgotPasswordRequest,
  LoginRequest,
  LoginResponse,
  ResetPasswordRequest,
  ResetPasswordWithCodeRequest,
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
  const data = (await request.post('/auth/login', body)) as LoginResponse & {
    Token?: string
    User?: AuthUser & { UserId?: number; Avatar?: string | null }
  }
  const token = data.token ?? data.Token ?? ''
  const rawUser = data.user ?? data.User
  if (token) {
    localStorage.setItem('access_token', token)
  }
  let user: AuthUser | undefined
  if (rawUser) {
    const u = rawUser as AuthUser & { UserId?: number; Avatar?: string | null }
    user = {
      userId: u.userId ?? u.UserId ?? 0,
      username: u.username,
      studentId: u.studentId,
      role: u.role,
      avatar: u.avatar ?? u.Avatar ?? null,
    }
    localStorage.setItem('auth_user', JSON.stringify(user))
  }
  const { pingActive } = await import('@/api/users')
  void pingActive().catch(() => {})
  return { token, user: user as AuthUser }
}

export async function forgotPassword(body: ForgotPasswordRequest): Promise<void> {
  await request.post('/auth/forgot-password', body)
}

export async function sendForgotPasswordCode(body: ForgotPasswordRequest): Promise<void> {
  await request.post('/auth/forgot-password', body)
}

export async function resetPasswordWithCode(body: ResetPasswordWithCodeRequest): Promise<void> {
  await request.post('/auth/reset-password-with-code', body)
}

export async function resetPassword(body: ResetPasswordRequest): Promise<void> {
  await request.post('/auth/reset-password', body)
}

export async function changePassword(body: ChangePasswordRequest): Promise<void> {
  await request.post('/auth/change-password', body)
}

export async function sendChangePasswordCode(): Promise<void> {
  await request.post('/auth/send-change-password-code')
}
