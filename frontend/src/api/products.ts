import { http } from './http'

export interface ProductItem {
  productId: number
  title: string
  price: number
  status: string
  condition?: string
  mainImageUrl?: string
  views: number
  createdAt: string
}

export async function getHotProducts(params: {
  page?: number
  pageSize?: number
  sort?: string
  q?: string
  categoryId?: number
  minPrice?: number
  maxPrice?: number
  condition?: string
} = {}) {
  const res = await http.get('/products', { params })
  return res.data as { items: ProductItem[]; total: number }
}

export async function getNewProducts(page = 1, pageSize = 6) {
  const res = await http.get('/products', {
    params: { sort: 'time', page, pageSize },
  })
  return res.data as { items: ProductItem[]; total: number }
}

export async function getCategories() {
  const res = await http.get('/categories')
  return res.data as { categoryId: number; name: string; description?: string; sortOrder: number }[]
}

export async function getBanners() {
  const res = await http.get('/banners')
  return res.data as { bannerId: number; imageUrl: string; linkUrl?: string; sortOrder: number }[]
}

export async function getNotices() {
  const res = await http.get('/notices')
  return res.data as { noticeId: number; title: string; content: string; createdAt: string }[]
}

export async function getProductDetail(id: number) {
  const res = await http.get(`/products/${id}`)
  const d = res.data as Record<string, unknown>
  return {
    productId: Number(d.productId ?? d.ProductId),
    sellerId: Number(d.sellerId ?? d.SellerId),
    sellerName: String(d.sellerName ?? d.SellerName ?? ''),
    sellerStudentId: String(d.sellerStudentId ?? d.SellerStudentId ?? ''),
    title: String(d.title ?? d.Title ?? ''),
    description: String(d.description ?? d.Description ?? ''),
    price: Number(d.price ?? d.Price ?? 0),
    quantity: Number(d.quantity ?? d.Quantity ?? 0),
    status: String(d.status ?? d.Status ?? ''),
    views: Number(d.views ?? d.Views ?? 0),
    imageUrls: (d.imageUrls ?? d.ImageUrls ?? []) as string[],
  }
}

export async function createProduct(data: {
  categoryId: number
  title: string
  description: string
  price: number
  quantity: number
  condition?: string
  imageUrls?: string[]
}) {
  const res = await http.post('/products', data)
  return res.data
}

export async function getMyProducts() {
  const res = await http.get('/products/mine')
  return res.data as ProductItem[]
}

export async function updateProduct(
  id: number,
  data: {
    title?: string
    description?: string
    price?: number
    quantity?: number
    categoryId?: number
    condition?: string
    imageUrls?: string[]
  },
) {
  const res = await http.put(`/products/${id}`, data)
  return res.data
}

export async function deleteProduct(id: number) {
  const res = await http.delete(`/products/${id}`)
  return res.data
}
