import { http } from './http'

export interface ReplyItem {
  commentId: number
  userId: number
  username: string
  content: string
  createdAt: string
}

export interface CommentItem {
  commentId: number
  userId: number
  username: string
  content: string
  createdAt: string
  replies: ReplyItem[]
}

export async function getComments(productId: number) {
  const res = await http.get(`/comments/product/${productId}`)
  return res.data as CommentItem[]
}

export async function createComment(productId: number, content: string, parentId?: number) {
  const res = await http.post(`/comments/product/${productId}`, {
    content,
    parentCommentId: parentId,
  })
  return res.data
}