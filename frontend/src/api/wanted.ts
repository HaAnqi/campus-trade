import { http } from './http'

export interface WantedListItem {
  wantedPostId: number
  title: string
  description: string
  campus: string
  preferredTradeLocation?: string
  budget?: number
  budgetMin?: number
  budgetMax?: number
  imageUrl?: string
  status: string
  username: string
  quoteCount: number
  createdAt: string
}

export interface WantedQuote {
  quoteId: number
  sellerId: number
  sellerName: string
  productId?: number
  productTitle?: string
  price: number
  preferredTradeLocation?: string
  message?: string
  status: string
  orderId?: number
  createdAt: string
}

export interface WantedDetail extends WantedListItem {
  userId: number
  categoryId?: number
  categoryName?: string
  quotes: WantedQuote[]
}

function normalizeListItem(raw: Record<string, unknown>): WantedListItem {
  return {
    wantedPostId: Number(raw.wantedPostId ?? raw.WantedPostId),
    title: String(raw.title ?? raw.Title ?? ''),
    description: String(raw.description ?? raw.Description ?? ''),
    campus: String(raw.campus ?? raw.Campus ?? ''),
    preferredTradeLocation: (raw.preferredTradeLocation ?? raw.PreferredTradeLocation) as string | undefined,
    budget: raw.budget != null || raw.Budget != null ? Number(raw.budget ?? raw.Budget) : undefined,
    budgetMin: raw.budgetMin != null || raw.BudgetMin != null ? Number(raw.budgetMin ?? raw.BudgetMin) : undefined,
    budgetMax: raw.budgetMax != null || raw.BudgetMax != null ? Number(raw.budgetMax ?? raw.BudgetMax) : undefined,
    imageUrl: (raw.imageUrl ?? raw.ImageUrl) as string | undefined,
    status: String(raw.status ?? raw.Status ?? ''),
    username: String(raw.username ?? raw.Username ?? ''),
    quoteCount: Number(raw.quoteCount ?? raw.QuoteCount ?? 0),
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ''),
  }
}

export async function getWantedPosts(campus?: string): Promise<WantedListItem[]> {
  const res = await http.get('/wanted', { params: campus ? { campus } : {} })
  return (res.data as Record<string, unknown>[]).map(normalizeListItem)
}

export async function getMyWantedPosts(): Promise<WantedListItem[]> {
  const res = await http.get('/wanted/mine')
  return (res.data as Record<string, unknown>[]).map(normalizeListItem)
}

export async function getWantedDetail(id: number): Promise<WantedDetail> {
  const res = await http.get(`/wanted/${id}`)
  const raw = res.data as Record<string, unknown>
  const quotesRaw = (raw.quotes ?? raw.Quotes ?? []) as Record<string, unknown>[]
  return {
    ...normalizeListItem(raw),
    userId: Number(raw.userId ?? raw.UserId),
    categoryId: raw.categoryId != null || raw.CategoryId != null ? Number(raw.categoryId ?? raw.CategoryId) : undefined,
    categoryName: (raw.categoryName ?? raw.CategoryName) as string | undefined,
    quotes: quotesRaw.map((q) => ({
      quoteId: Number(q.quoteId ?? q.QuoteId),
      sellerId: Number(q.sellerId ?? q.SellerId),
      sellerName: String(q.sellerName ?? q.SellerName ?? ''),
      productId: q.productId != null || q.ProductId != null ? Number(q.productId ?? q.ProductId) : undefined,
      productTitle: (q.productTitle ?? q.ProductTitle) as string | undefined,
      price: Number(q.price ?? q.Price ?? 0),
      preferredTradeLocation: (q.preferredTradeLocation ?? q.PreferredTradeLocation) as string | undefined,
      message: (q.message ?? q.Message) as string | undefined,
      status: String(q.status ?? q.Status ?? ''),
      orderId: q.orderId != null || q.OrderId != null ? Number(q.orderId ?? q.OrderId) : undefined,
      createdAt: String(q.createdAt ?? q.CreatedAt ?? ''),
    })),
  }
}

export function formatWantedBudget(item: Pick<WantedListItem, 'budgetMin' | 'budgetMax' | 'budget'>) {
  const min = item.budgetMin
  const max = item.budgetMax
  if (min != null && max != null) return `¥${min.toFixed(0)} - ¥${max.toFixed(0)}`
  if (min != null) return `¥${min.toFixed(0)} 起`
  if (max != null) return `¥${max.toFixed(0)} 以内`
  if (item.budget != null) return `¥${item.budget.toFixed(0)}`
  return '面议'
}

export async function createWantedPost(data: {
  title: string
  description: string
  campus: string
  categoryId?: number
  budgetMin?: number
  budgetMax?: number
  imageUrl?: string
  preferredTradeLocation?: string
}) {
  const res = await http.post('/wanted', data)
  const raw = res.data as Record<string, unknown>
  return { wantedPostId: Number(raw.wantedPostId ?? raw.WantedPostId ?? 0) }
}

export async function submitWantedQuote(wantedPostId: number, data: {
  price: number
  preferredTradeLocation: string
  message?: string
}) {
  const res = await http.post(`/wanted/${wantedPostId}/quotes`, data)
  return res.data as { quoteId: number }
}

export async function acceptWantedQuote(quoteId: number, data: {
  tradeLocation: string
  tradeTime?: string
  contactQq?: string
  contactWeChat?: string
  contactPhone?: string
}) {
  const res = await http.post(`/wanted/quotes/${quoteId}/accept`, data)
  return res.data as { orderId: number }
}

export async function closeWantedPost(id: number) {
  const res = await http.post(`/wanted/${id}/close`)
  return res.data
}
