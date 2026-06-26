import { http } from './http'

export interface StatusCount {
  status: string
  count: number
}

export interface DailyTrend {
  date: string
  orderCount: number
  tradeAmount: number
}

export interface DashboardAnalytics {
  ordersByStatus: StatusCount[]
  productsByStatus: StatusCount[]
  supportTicketsByStatus: StatusCount[]
  wantedPostsByStatus: StatusCount[]
  ordersLast7Days: DailyTrend[]
  completedOrders: number
  cancelledOrders: number
  completedTradeAmount: number
  openWantedPosts: number
  pendingSupportTickets: number
}

export interface DashboardData {
  userCount: number
  pendingProducts: number
  pendingOrders: number
  productCount: number
  analytics: DashboardAnalytics
}

function normalizeStatusCount(raw: Record<string, unknown>): StatusCount {
  return {
    status: String(raw.status ?? raw.Status ?? ''),
    count: Number(raw.count ?? raw.Count ?? 0),
  }
}

function normalizeDailyTrend(raw: Record<string, unknown>): DailyTrend {
  return {
    date: String(raw.date ?? raw.Date ?? ''),
    orderCount: Number(raw.orderCount ?? raw.OrderCount ?? 0),
    tradeAmount: Number(raw.tradeAmount ?? raw.TradeAmount ?? 0),
  }
}

function normalizeAnalytics(raw: Record<string, unknown>): DashboardAnalytics {
  const list = (key: string, alt: string) =>
    ((raw[key] ?? raw[alt] ?? []) as Record<string, unknown>[]).map(normalizeStatusCount)
  return {
    ordersByStatus: list('ordersByStatus', 'OrdersByStatus'),
    productsByStatus: list('productsByStatus', 'ProductsByStatus'),
    supportTicketsByStatus: list('supportTicketsByStatus', 'SupportTicketsByStatus'),
    wantedPostsByStatus: list('wantedPostsByStatus', 'WantedPostsByStatus'),
    ordersLast7Days: ((raw.ordersLast7Days ?? raw.OrdersLast7Days ?? []) as Record<string, unknown>[]).map(
      normalizeDailyTrend,
    ),
    completedOrders: Number(raw.completedOrders ?? raw.CompletedOrders ?? 0),
    cancelledOrders: Number(raw.cancelledOrders ?? raw.CancelledOrders ?? 0),
    completedTradeAmount: Number(raw.completedTradeAmount ?? raw.CompletedTradeAmount ?? 0),
    openWantedPosts: Number(raw.openWantedPosts ?? raw.OpenWantedPosts ?? 0),
    pendingSupportTickets: Number(raw.pendingSupportTickets ?? raw.PendingSupportTickets ?? 0),
  }
}

export async function getDashboard(): Promise<DashboardData> {
  const res = await http.get('/admin/dashboard')
  const d = res.data as Record<string, unknown>
  return {
    userCount: Number(d.userCount ?? d.UserCount ?? 0),
    pendingProducts: Number(d.pendingProducts ?? d.PendingProducts ?? 0),
    pendingOrders: Number(d.pendingOrders ?? d.PendingOrders ?? 0),
    productCount: Number(d.productCount ?? d.ProductCount ?? 0),
    analytics: normalizeAnalytics((d.analytics ?? d.Analytics ?? {}) as Record<string, unknown>),
  }
}

export interface CategoryItem {
  categoryId: number
  name: string
  description?: string
  sortOrder: number
  createdAt: string
  updatedAt: string
}

export interface NoticeItem {
  noticeId: number
  title: string
  content: string
  publishedBy: number
  publisher?: { username: string }
  isActive: boolean
  createdAt: string
  updatedAt: string
}

export interface BannerItem {
  bannerId: number
  imageUrl: string
  linkUrl?: string
  sortOrder: number
  isActive: boolean
  createdAt: string
  updatedAt: string
}

export interface UserItem {
  userId: number
  username: string
  studentId: string
  email?: string
  phone?: string
  role: string
  isActive: boolean
  creditScore: number
  createdAt: string
}

export async function listCategories() {
  const res = await http.get('/admin/categories')
  return res.data as CategoryItem[]
}

export async function createCategory(data: { name: string; description?: string; sortOrder?: number }) {
  const res = await http.post('/admin/categories', data)
  return res.data
}

export async function updateCategory(id: number, data: { name?: string; description?: string; sortOrder?: number }) {
  const res = await http.put(`/admin/categories/${id}`, data)
  return res.data
}

export async function deleteCategory(id: number) {
  await http.delete(`/admin/categories/${id}`)
}

export async function listNotices(isActive?: boolean) {
  const res = await http.get('/admin/notices', { params: { isActive } })
  return res.data as NoticeItem[]
}

export async function getNotice(id: number) {
  const res = await http.get(`/admin/notices/${id}`)
  return res.data
}

export async function createNotice(data: { title: string; content: string; isActive?: boolean }) {
  const res = await http.post('/admin/notices', data)
  return res.data
}

export async function updateNotice(id: number, data: { title?: string; content?: string; isActive?: boolean }) {
  const res = await http.put(`/admin/notices/${id}`, data)
  return res.data
}

export async function deleteNotice(id: number) {
  await http.delete(`/admin/notices/${id}`)
}

export async function listBanners(isActive?: boolean) {
  const res = await http.get('/admin/banners', { params: { isActive } })
  return res.data as BannerItem[]
}

export async function getBanner(id: number) {
  const res = await http.get(`/admin/banners/${id}`)
  return res.data
}

export async function createBanner(data: { imageUrl: string; linkUrl?: string; sortOrder?: number; isActive?: boolean }) {
  const res = await http.post('/admin/banners', data)
  return res.data
}

export async function updateBanner(id: number, data: { imageUrl?: string; linkUrl?: string; sortOrder?: number; isActive?: boolean }) {
  const res = await http.put(`/admin/banners/${id}`, data)
  return res.data
}

export async function deleteBanner(id: number) {
  await http.delete(`/admin/banners/${id}`)
}

export async function listUsers(role?: string, isActive?: boolean) {
  const res = await http.get('/admin/users', { params: { role, isActive } })
  return res.data as UserItem[]
}

export async function updateUserStatus(id: number, isActive: boolean) {
  await http.put(`/admin/users/${id}/status`, { isActive })
}

export async function deleteUser(id: number) {
  await http.delete(`/admin/users/${id}`)
}

export async function reviewProduct(id: number, approve: boolean) {
  const res = await http.post(`/admin/products/${id}/review`, { approve })
  return res.data
}
