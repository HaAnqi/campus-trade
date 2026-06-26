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
  const user = data.user ?? data.User
  if (token) {
    localStorage.setItem('access_token', token)
  }
  if (user) {
    const avatar = user.avatar ?? user.Avatar ?? null
    localStorage.setItem(
      'auth_user',
      JSON.stringify({
        userId: user.userId ?? user.UserId,
        username: user.username,
        studentId: user.studentId,
        role: user.role,
        avatar,
      }),
    )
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
