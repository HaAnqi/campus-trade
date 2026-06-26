import { http } from './http'

export interface OrderListItem {
  orderId: number
  productId: number
  productTitle: string
  status: string
  paymentStatus: string
  totalAmount: number
  isBuyer?: boolean
  counterpartyName?: string
  buyerName?: string
  sellerName?: string
  createdAt: string
}

export interface OrderDetail {
  orderId: number
  buyerId: number
  buyerName: string
  buyerStudentId: string
  sellerId: number
  sellerName: string
  sellerStudentId: string
  productId: number
  productTitle: string
  productStatus?: string
  quantity: number
  price: number
  totalAmount: number
  paymentMethod: string
  paymentStatus: string
  status: string
  tradeLocation: string
  tradeTime?: string
  remark?: string
  createdAt: string
  updatedAt?: string
  buyerCompleteConfirmed?: boolean
  sellerCompleteConfirmed?: boolean
  hasReviewed?: boolean
  contactQq?: string
  contactWeChat?: string
  contactPhone?: string
}

export interface CreateOrderPayload {
  productId: number
  quantity: number
  tradeLocation: string
  tradeTime?: string
  remark?: string
  paymentMethod?: string
  contactQq?: string
  contactWeChat?: string
  contactPhone?: string
}

function normalizeOrderDetail(raw: Record<string, unknown>): OrderDetail {
  return {
    orderId: Number(raw.orderId ?? raw.OrderId),
    buyerId: Number(raw.buyerId ?? raw.BuyerId),
    buyerName: String(raw.buyerName ?? raw.BuyerName ?? ''),
    buyerStudentId: String(raw.buyerStudentId ?? raw.BuyerStudentId ?? ''),
    sellerId: Number(raw.sellerId ?? raw.SellerId),
    sellerName: String(raw.sellerName ?? raw.SellerName ?? ''),
    sellerStudentId: String(raw.sellerStudentId ?? raw.SellerStudentId ?? ''),
    productId: Number(raw.productId ?? raw.ProductId),
    productTitle: String(raw.productTitle ?? raw.ProductTitle ?? ''),
    productStatus: String(raw.productStatus ?? raw.ProductStatus ?? ''),
    quantity: Number(raw.quantity ?? raw.Quantity),
    price: Number(raw.price ?? raw.Price),
    totalAmount: Number(raw.totalAmount ?? raw.TotalAmount),
    paymentMethod: String(raw.paymentMethod ?? raw.PaymentMethod ?? 'Offline'),
    paymentStatus: String(raw.paymentStatus ?? raw.PaymentStatus ?? 'Unpaid'),
    status: String(raw.status ?? raw.Status ?? ''),
    tradeLocation: String(raw.tradeLocation ?? raw.TradeLocation ?? ''),
    tradeTime: (raw.tradeTime ?? raw.TradeTime) as string | undefined,
    remark: (raw.remark ?? raw.Remark) as string | undefined,
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ''),
    updatedAt: String(raw.updatedAt ?? raw.UpdatedAt ?? raw.createdAt ?? raw.CreatedAt ?? ''),
    buyerCompleteConfirmed: Boolean(raw.buyerCompleteConfirmed ?? raw.BuyerCompleteConfirmed),
    sellerCompleteConfirmed: Boolean(raw.sellerCompleteConfirmed ?? raw.SellerCompleteConfirmed),
    hasReviewed: Boolean(raw.hasReviewed ?? raw.HasReviewed),
    contactQq: (raw.contactQq ?? raw.ContactQq) as string | undefined,
    contactWeChat: (raw.contactWeChat ?? raw.ContactWeChat) as string | undefined,
    contactPhone: (raw.contactPhone ?? raw.ContactPhone) as string | undefined,
  }
}

export const paymentMethodOptions = [
  { value: 'Offline', label: '校内面交', icon: '🤝', desc: '约定地点当面交易，无需线上支付' },
] as const

export interface AdminOrderItem {
  orderId: number
  productId: number
  productTitle: string
  status: string
  paymentStatus: string
  totalAmount: number
  buyerName: string
  sellerName: string
  createdAt: string
}

const statusLabels: Record<string, string> = {
  PendingConfirm: '待确认',
  InProgress: '交易中',
  Completed: '已完成',
  Cancelled: '已取消',
}

export function getOrderStatusLabel(status: string) {
  return statusLabels[status] ?? status
}

const productStatusLabels: Record<string, string> = {
  PendingReview: '待审核',
  OnShelf: '在售',
  OffShelf: '已下架',
  SoldOut: '已售出',
}

export function getProductStatusLabel(status: string) {
  return productStatusLabels[status] ?? status
}

export async function getOrders(status?: string) {
  const res = await http.get('/orders', {
    params: status ? { status } : {},
  })
  const list = res.data as Record<string, unknown>[]
  return list.map(normalizeOrderListItem)
}

function normalizeOrderListItem(raw: Record<string, unknown>): OrderListItem {
  return {
    orderId: Number(raw.orderId ?? raw.OrderId),
    productId: Number(raw.productId ?? raw.ProductId),
    productTitle: String(raw.productTitle ?? raw.ProductTitle ?? ''),
    status: String(raw.status ?? raw.Status ?? ''),
    paymentStatus: String(raw.paymentStatus ?? raw.PaymentStatus ?? ''),
    totalAmount: Number(raw.totalAmount ?? raw.TotalAmount),
    isBuyer: Boolean(raw.isBuyer ?? raw.IsBuyer),
    counterpartyName: String(raw.counterpartyName ?? raw.CounterpartyName ?? ''),
    buyerName: String(raw.buyerName ?? raw.BuyerName ?? ''),
    sellerName: String(raw.sellerName ?? raw.SellerName ?? ''),
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ''),
  }
}

export async function getOrderDetail(id: number) {
  const res = await http.get(`/orders/${id}`)
  return normalizeOrderDetail(res.data as Record<string, unknown>)
}

export async function createOrder(payload: CreateOrderPayload) {
  const res = await http.post('/orders', payload)
  const data = res.data as { orderId?: number; OrderId?: number; status?: string; Status?: string }
  return {
    orderId: Number(data.orderId ?? data.OrderId),
    status: String(data.status ?? data.Status ?? 'PendingConfirm'),
  }
}

export async function cancelOrder(id: number) {
  const res = await http.post(`/orders/${id}/cancel`)
  return res.data
}

export async function sellerConfirm(id: number) {
  const res = await http.post(`/orders/${id}/seller-confirm`)
  return res.data
}

export async function buyerComplete(id: number) {
  const res = await http.post(`/orders/${id}/complete`)
  return res.data
}

export async function sellerCompleteOrder(id: number) {
  const res = await http.post(`/orders/${id}/seller-complete`)
  return res.data
}

export async function hideOrder(id: number) {
  const res = await http.post(`/orders/${id}/hide`)
  return res.data
}

export async function submitReview(
  orderId: number,
  payload: { revieweeId: number; rating: number; content?: string },
) {
  const res = await http.post(`/orders/${orderId}/review`, {
    orderId,
    ...payload,
  })
  return res.data
}

export async function getAdminOrders(status?: string) {
  const res = await http.get('/admin/orders', {
    params: status ? { status } : {},
  })
  return res.data as AdminOrderItem[]
}

export interface OrderNotificationItem {
  notificationId: string
  orderId: number
  status: string
  content: string
  createdAt: string
}

const TRADE_READ_KEY = 'trade_notifications_read_at'

export function getTradeNotificationsReadAt(): string | null {
  return localStorage.getItem(TRADE_READ_KEY)
}

export function markTradeNotificationsReadLocal() {
  localStorage.setItem(TRADE_READ_KEY, new Date().toISOString())
}

function normalizeOrderNotification(raw: Record<string, unknown>): OrderNotificationItem {
  return {
    notificationId: String(raw.notificationId ?? raw.NotificationId ?? ''),
    orderId: Number(raw.orderId ?? raw.OrderId),
    status: String(raw.status ?? raw.Status ?? ''),
    content: String(raw.content ?? raw.Content ?? ''),
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ''),
  }
}

export async function getOrderNotifications(): Promise<OrderNotificationItem[]> {
  const res = await http.get('/orders/notifications')
  const list = res.data as Record<string, unknown>[]
  return list.map(normalizeOrderNotification)
}

export async function getOrderNotificationUnreadCount(): Promise<number> {
  const since = getTradeNotificationsReadAt()
  const res = await http.get('/orders/notifications/unread-count', {
    params: since ? { since } : {},
  })
  return Number((res.data as { count?: number; Count?: number }).count ?? (res.data as { Count?: number }).Count ?? 0)
}
