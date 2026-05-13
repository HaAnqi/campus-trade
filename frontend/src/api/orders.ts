import { http } from './http'

export interface OrderItem {
  orderId: number
  productId: number
  productName: string
  productPrice: number
  quantity: number
  totalAmount: number
  status: string
  buyerId: number
  buyerName: string
  sellerId: number
  sellerName: string
  createdAt: string
  updatedAt: string
}

export async function getOrders(status?: string) {
  const res = await http.get('/orders', {
    params: status ? { status } : {},
  })
  return res.data as { items: OrderItem[]; total: number }
}

export async function getOrderDetail(id: number) {
  const res = await http.get(`/orders/${id}`)
  return res.data as OrderItem
}

export async function createOrder(productId: number, quantity: number) {
  const res = await http.post('/orders', { productId, quantity })
  return res.data
}

export async function updateOrderStatus(id: number, status: string) {
  const res = await http.put(`/orders/${id}/status`, { status })
  return res.data
}

export async function cancelOrder(id: number) {
  const res = await http.delete(`/orders/${id}`)
  return res.data
}
