import { http } from './http'

export type TicketCategory = 'Suggestion' | 'PlatformUpdate' | 'TransactionIssue' | 'Appeal'
export type TicketStatus = 'Pending' | 'Processing' | 'Resolved' | 'Rejected'

export interface SupportTicket {
  ticketId: number
  category: TicketCategory
  orderId?: number
  title: string
  content: string
  status: TicketStatus
  adminReply?: string
  imageUrls?: string[]
  username?: string
  studentId?: string
  createdAt: string
  updatedAt: string
}

export const ticketCategoryOptions = [
  { value: 'Suggestion', label: '功能建议' },
  { value: 'PlatformUpdate', label: '平台更新意见' },
  { value: 'TransactionIssue', label: '交易问题反馈' },
  { value: 'Appeal', label: '交易申诉' },
] as const

export const ticketStatusLabels: Record<TicketStatus, string> = {
  Pending: '待处理',
  Processing: '处理中',
  Resolved: '已解决',
  Rejected: '已驳回',
}

function normalizeTicket(raw: Record<string, unknown>): SupportTicket {
  const imgs = raw.imageUrls ?? raw.ImageUrls
  return {
    ticketId: Number(raw.ticketId ?? raw.TicketId),
    category: String(raw.category ?? raw.Category) as TicketCategory,
    orderId: raw.orderId != null || raw.OrderId != null ? Number(raw.orderId ?? raw.OrderId) : undefined,
    title: String(raw.title ?? raw.Title ?? ''),
    content: String(raw.content ?? raw.Content ?? ''),
    status: String(raw.status ?? raw.Status) as TicketStatus,
    adminReply: (raw.adminReply ?? raw.AdminReply) as string | undefined,
    imageUrls: Array.isArray(imgs) ? (imgs as string[]) : undefined,
    username: (raw.username ?? raw.Username) as string | undefined,
    studentId: (raw.studentId ?? raw.StudentId) as string | undefined,
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ''),
    updatedAt: String(raw.updatedAt ?? raw.UpdatedAt ?? ''),
  }
}

export async function submitSupportTicket(data: {
  category: TicketCategory
  title: string
  content: string
  orderId?: number
  imageUrls?: string[]
}) {
  const res = await http.post('/support/tickets', data)
  const raw = res.data as Record<string, unknown>
  return {
    ticketId: Number(raw.ticketId ?? raw.TicketId ?? 0),
    message: String(raw.message ?? raw.Message ?? '提交成功'),
  }
}

export async function getMySupportTickets(): Promise<SupportTicket[]> {
  const res = await http.get('/support/tickets/mine')
  return (res.data as Record<string, unknown>[]).map(normalizeTicket)
}

export async function getSupportTicketDetail(id: number): Promise<SupportTicket> {
  const res = await http.get(`/support/tickets/${id}`)
  return normalizeTicket(res.data as Record<string, unknown>)
}

export async function chatWithSupport(message: string) {
  try {
    const res = await http.post('/support/chat', { message })
    const raw = res.data as Record<string, unknown>
    return {
      reply: String(raw.reply ?? raw.Reply ?? ''),
      suggestions: (raw.suggestions ?? raw.Suggestions ?? []) as string[],
      source: String(raw.source ?? raw.Source ?? 'faq'),
      matchedQuestion: (raw.matchedQuestion ?? raw.MatchedQuestion) as string | undefined,
      category: (raw.category ?? raw.Category) as string | undefined,
    }
  } catch {
    const fallback = matchFallbackChat(message)
    return { ...fallback, source: 'fallback', category: undefined }
  }
}

export interface FaqCategory {
  category: string
  items: { question: string; answer: string }[]
}

/** 后端未启动时的本地常见问题（与 SupportFaqData 核心条目一致） */
export const fallbackSupportFaq: FaqCategory[] = [
  {
    category: '交易流程',
    items: [
      { question: '如何下单购买商品？', answer: '进入商品详情 → 点击「下单」→ 填写交易地点 → 等待卖家确认接单 → 面交后双方确认完成。' },
      { question: '可以线上支付吗？', answer: '不可以，本平台仅支持校内面交，请当面验货后再交易。' },
      { question: '商品怎么发布？', answer: '登录后点击「发布商品」，填写标题、分类、校区、价格、描述并上传图片后提交。' },
    ],
  },
  {
    category: '求购模块',
    items: [
      { question: '求购怎么用？', answer: '在「求购」页发布需求，卖家应标报价，你接受报价后会生成待确认订单。' },
      { question: '发布求购失败怎么办？', answer: '请确认已登录，并检查后端是否已启动（localhost:5000）。刷新页面后重试。' },
    ],
  },
  {
    category: '账号与安全',
    items: [
      { question: '忘记密码怎么办？', answer: '在登录页使用「忘记密码」，通过注册邮箱找回。' },
      { question: '信用分是什么？', answer: '信用分满分 100，完成交易、获得好评会提升，违规或差评会降低。' },
    ],
  },
  {
    category: '客服与申诉',
    items: [
      { question: '如何联系人工客服？', answer: '点击「人工申诉」或「反馈申诉」提交工单，管理员会在后台处理。' },
      { question: '交易纠纷怎么处理？', answer: '在反馈申诉中选择「交易申诉」，填写订单号和问题描述。' },
    ],
  },
]

function matchFallbackChat(message: string) {
  const q = message.trim().toLowerCase()
  if (!q) {
    return {
      reply: '你好！我是校园二手智能客服，可从左侧常见问题选择，或直接输入「怎么发布商品」「如何下单」等。',
      suggestions: ['商品怎么发布', '如何下单购买商品？', '求购怎么用？', '可以线上支付吗？'],
      matchedQuestion: undefined as string | undefined,
    }
  }
  let best: { question: string; answer: string; score: number } | null = null
  for (const cat of fallbackSupportFaq) {
    for (const item of cat.items) {
      let score = 0
      if (q.includes(item.question.toLowerCase())) score += 10
      for (const kw of item.question.replace(/[？?]/g, '').split(/[\s，、]+/)) {
        if (kw.length >= 2 && q.includes(kw.toLowerCase())) score += 2
      }
      if (score > 0 && (!best || score > best.score)) {
        best = { question: item.question, answer: item.answer, score }
      }
    }
  }
  if (best) {
    return {
      reply: best.answer,
      suggestions: fallbackSupportFaq.flatMap((c) => c.items.map((i) => i.question)).slice(0, 4),
      matchedQuestion: best.question,
    }
  }
  return {
    reply: '暂未匹配到相关问题。可尝试左侧常见问题，或前往「反馈申诉」提交工单。',
    suggestions: ['商品怎么发布', '如何下单购买商品？', '求购怎么用？'],
    matchedQuestion: undefined as string | undefined,
  }
}

export async function getSupportFaq(): Promise<FaqCategory[]> {
  try {
    const res = await http.get('/support/faq')
    return (res.data as Record<string, unknown>[]).map((c) => ({
      category: String(c.category ?? c.Category ?? ''),
      items: ((c.items ?? c.Items ?? []) as Record<string, unknown>[]).map((i) => ({
        question: String(i.question ?? i.Question ?? ''),
        answer: String(i.answer ?? i.Answer ?? ''),
      })),
    }))
  } catch {
    return fallbackSupportFaq
  }
}

export async function getAdminSupportTickets(params?: { status?: string; category?: string }) {
  const res = await http.get('/admin/support/tickets', { params })
  return (res.data as Record<string, unknown>[]).map(normalizeTicket)
}

export async function getPendingSupportTicketCount(): Promise<number> {
  const res = await http.get('/admin/support/tickets/pending-count')
  const raw = res.data as Record<string, unknown>
  return Number(raw.count ?? raw.Count ?? 0)
}

export async function processSupportTicket(
  id: number,
  data: { status: TicketStatus; adminReply: string },
) {
  const res = await http.post(`/admin/support/tickets/${id}/process`, data)
  return res.data
}
