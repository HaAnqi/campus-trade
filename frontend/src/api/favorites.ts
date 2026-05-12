import { http } from './http'

export interface FavoriteItem {
  productId: number
  title: string
  price: number
  mainImageUrl?: string
  favoritesCount: number
  createdAt: string
}

export async function toggleFavorite(productId: number) {
  const res = await http.post(`/favorites/${productId}/toggle`)
  return res.data as { isFavorited: boolean }
}

export async function checkFavorite(productId: number) {
  const res = await http.get(`/favorites/${productId}/check`)
  return res.data as { isFavorited: boolean }
}

export async function getMyFavorites(page = 1, pageSize = 12) {
  const res = await http.get('/favorites/my', {
    params: { page, pageSize },
  })
  return res.data as { items: FavoriteItem[]; total: number }
}