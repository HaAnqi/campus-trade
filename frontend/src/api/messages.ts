import { http } from './http'

export interface MessageItem {
  messageId: number
  senderId: number
  senderName: string
  senderAvatar: string
  content: string
  isRead: boolean
  createdAt: string
}

export interface ConversationItem {
  userId: number
  username: string
  avatar: string
  lastMessage: string
  lastTime: string
  unreadCount: number
  isOnline: boolean
}

export interface TradeNotificationItem {
  messageId: number
  senderId: number
  senderName: string
  content: string
  isRead: boolean
  createdAt: string
}

function normalizeConversation(raw: Record<string, unknown>): ConversationItem {
  return {
    userId: Number(raw.userId ?? raw.UserId),
    username: String(raw.username ?? raw.Username ?? ''),
    avatar: String(raw.avatar ?? raw.Avatar ?? ''),
    lastMessage: String(raw.lastMessage ?? raw.LastMessage ?? ''),
    lastTime: String(raw.lastTime ?? raw.LastTime ?? ''),
    unreadCount: Number(raw.unreadCount ?? raw.UnreadCount ?? 0),
    isOnline: Boolean(raw.isOnline ?? raw.IsOnline),
  }
}

function normalizeMessage(raw: Record<string, unknown>): MessageItem {
  return {
    messageId: Number(raw.messageId ?? raw.MessageId),
    senderId: Number(raw.senderId ?? raw.SenderId),
    senderName: String(raw.senderName ?? raw.SenderName ?? ''),
    senderAvatar: String(raw.senderAvatar ?? raw.SenderAvatar ?? ''),
    content: String(raw.content ?? raw.Content ?? ''),
    isRead: Boolean(raw.isRead ?? raw.IsRead),
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ''),
  }
}

function normalizeTradeNotification(raw: Record<string, unknown>): TradeNotificationItem {
  return {
    messageId: Number(raw.messageId ?? raw.MessageId),
    senderId: Number(raw.senderId ?? raw.SenderId),
    senderName: String(raw.senderName ?? raw.SenderName ?? ''),
    content: String(raw.content ?? raw.Content ?? ''),
    isRead: Boolean(raw.isRead ?? raw.IsRead),
    createdAt: String(raw.createdAt ?? raw.CreatedAt ?? ''),
  }
}

export async function getConversations() {
  const res = await http.get('/messages/conversations')
  const list = res.data as Record<string, unknown>[]
  return list.map(normalizeConversation)
}

export async function getConversation(otherUserId: number) {
  const res = await http.get(`/messages/conversation/${otherUserId}`)
  const list = res.data as Record<string, unknown>[]
  return list.map(normalizeMessage)
}

export async function sendMessage(receiverId: number, content: string) {
  const res = await http.post('/messages/send', { receiverId, content })
  return res.data
}

export async function markAsRead(senderId: number) {
  const res = await http.post(`/messages/read/${senderId}`)
  return res.data
}

export async function getUnreadCount() {
  const res = await http.get('/messages/unread-count')
  return Number((res.data as { count?: number; Count?: number }).count ?? (res.data as { Count?: number }).Count ?? 0)
}

export async function getTradeNotifications() {
  const res = await http.get('/messages/trade-notifications')
  const list = res.data as Record<string, unknown>[]
  return list.map(normalizeTradeNotification)
}

export async function getTradeUnreadCount() {
  const res = await http.get('/messages/trade-notifications/unread-count')
  return Number((res.data as { count?: number; Count?: number }).count ?? (res.data as { Count?: number }).Count ?? 0)
}

export async function markTradeNotificationsRead() {
  const res = await http.post('/messages/trade-notifications/read')
  return res.data
}

export function notifyMessagesRead() {
  window.dispatchEvent(new CustomEvent('messages-read'))
}

export function notifyTradeRead() {
  window.dispatchEvent(new CustomEvent('trade-read'))
}
