/** 登录：邮箱、用户名或学号三选一 */

export type LoginByEmail = {
  email: string
  password: string
}

export type LoginByUsername = {
  username: string
  password: string
}

export type LoginByStudentId = {
  studentId: string
  password: string
}

export type LoginRequest = LoginByEmail | LoginByUsername | LoginByStudentId

export type AuthUser = {
  userId: number
  username: string
  studentId: string
  role: string
  avatar?: string | null
}

export type LoginResponse = {
  token: string
  user: AuthUser
}

export type ForgotPasswordRequest = {
  /** 学号（校园标识，PRD 必填且唯一） */
  studentId: string
  /** 与账号绑定的邮箱，用于接收重置链接或验证码 */
  email: string
}

export type ResetPasswordRequest = {
  token: string
  newPassword: string
}

export type ResetPasswordWithCodeRequest = {
  studentId: string
  email: string
  verificationCode: string
  newPassword: string
}

export type ChangePasswordRequest = {
  currentPassword: string
  newPassword: string
  verificationCode: string
}
