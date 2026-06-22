export function getUserIdFromToken(): number {
  const fromStorage = localStorage.getItem('auth_user')
  if (fromStorage) {
    try {
      const user = JSON.parse(fromStorage) as { userId?: number; UserId?: number }
      const id = user.userId ?? user.UserId
      if (id) return Number(id)
    } catch {
      /* ignore */
    }
  }

  const token = localStorage.getItem('access_token')
  if (!token) return 0
  try {
    const payload = token.split('.')[1]
    if (!payload) return 0
    const decoded = JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/'))) as Record<
      string,
      string | number
    >
    const id =
      decoded.sub ??
      decoded.nameid ??
      decoded[
        'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'
      ]
    return id ? Number(id) : 0
  } catch {
    return 0
  }
}
