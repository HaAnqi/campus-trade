import { http } from './http'
import type { ProductItem } from './products'

export interface UserProfile {
  userId: number
  username: string
  studentId: string
  email?: string
  phone?: string
  realName?: string
  role: string
  creditScore: number
  createdAt: string
  updatedAt?: string
  avatar?: string
  onSaleCount?: number
  completedBuyCount?: number
  completedSellCount?: number
}

export interface UserBrief {
  userId: number
  username: string
  studentId: string
}

export interface UserShop {
  userId: number
  username: string
  products: ProductItem[]
}

function normalizeProfile(raw: Record<string, unknown>): UserProfile {
  return {
    userId: Number(raw.userId ?? raw.UserId),
    username: String(raw.username ?? raw.Username ?? ''),
    studentId: String(raw.studentId ?? raw.StudentId ?? ''),
    email: (raw.email ?? raw.Email) as string | undefined,
    phone: (raw.phone ?? raw.Phone) as string | undefined,
    realName: (raw.realName ?? raw.RealName) as string | undefined,
    role: String(raw.role ?? raw.Role ?? ''),
    creditScore: Number(raw.creditScore ?? raw.CreditScore ?? 100),
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ''),
    avatar: (raw.avatar ?? raw.Avatar) as string | undefined,
    onSaleCount: Number(raw.onSaleCount ?? raw.OnSaleCount ?? 0),
    completedBuyCount: Number(raw.completedBuyCount ?? raw.CompletedBuyCount ?? 0),
    completedSellCount: Number(raw.completedSellCount ?? raw.CompletedSellCount ?? 0),
  }
}

export async function getMyProfile(): Promise<UserProfile> {
  const res = await http.get('/users/me')
  return normalizeProfile(res.data as Record<string, unknown>)
}

export async function updateMyProfile(payload: {
  email?: string
  phone?: string
  realName?: string
  avatar?: string
}): Promise<UserProfile> {
  const res = await http.put('/users/me', payload)
  return normalizeProfile(res.data as Record<string, unknown>)
}

export async function pingActive() {
  await http.post('/users/active')
}

export async function getUserPresence(userId: number) {
  const res = await http.get(`/users/${userId}/presence`)
  const raw = res.data as Record<string, unknown>
  return {
    userId: Number(raw.userId ?? raw.UserId),
    isOnline: Boolean(raw.isOnline ?? raw.IsOnline),
    lastActiveAt: (raw.lastActiveAt ?? raw.LastActiveAt) as string | undefined,
  }
}

export async function getUserBrief(userId: number): Promise<UserBrief> {
  const res = await http.get(`/users/${userId}/brief`)
  const raw = res.data as Record<string, unknown>
  return {
    userId: Number(raw.userId ?? raw.UserId),
    username: String(raw.username ?? raw.Username ?? ''),
    studentId: String(raw.studentId ?? raw.StudentId ?? ''),
  }
}

export async function getUserShop(userId: number): Promise<UserShop> {
  const res = await http.get(`/users/${userId}/shop`)
  const raw = res.data as Record<string, unknown>
  const productsRaw = (raw.products ?? raw.Products ?? []) as Record<string, unknown>[]
  return {
    userId: Number(raw.userId ?? raw.UserId),
    username: String(raw.username ?? raw.Username ?? ''),
    products: productsRaw.map((p) => ({
      productId: Number(p.productId ?? p.ProductId),
      title: String(p.title ?? p.Title ?? ''),
      price: Number(p.price ?? p.Price),
      status: String(p.status ?? p.Status ?? ''),
      condition: (p.condition ?? p.Condition) as string | undefined,
      mainImageUrl: (p.mainImageUrl ?? p.MainImageUrl) as string | undefined,
      views: Number(p.views ?? p.Views ?? 0),
      createdAt: String(p.createdAt ?? p.CreatedAt ?? ''),
    })),
  }
}
