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
  const res = await http.get('/admin/banners', {
    params: { isActive: true },
  })
  return res.data as { bannerId: number; imageUrl: string; linkUrl?: string; sortOrder: number }[]
}

export async function getProductDetail(id: number) {
  const res = await http.get(`/products/${id}`)
  return res.data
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
