import { http } from './http'

export interface MessageItem {
  messageId: number
  senderId: number
  senderName: string
  content: string
  isRead: boolean
  createdAt: string
}

export interface ConversationItem {
  userId: number
  username: string
  lastMessage: string
  lastTime: string
  unreadCount: number
}

export async function getConversations() {
  const res = await http.get('/messages/conversations')
  return res.data as ConversationItem[]
}

export async function getConversation(otherUserId: number) {
  const res = await http.get(`/messages/conversation/${otherUserId}`)
  return res.data as MessageItem[]
}

export async function sendMessage(receiverId: number, content: string) {
  const res = await http.post('/messages/send', { receiverId, content })
  return res.data
}

export async function markAsRead(senderId: number) {
  const res = await http.post(`/messages/read/${senderId}`)
  return res.data
}
