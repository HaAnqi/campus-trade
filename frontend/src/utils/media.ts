/** 将历史绝对地址或 API 域名统一为当前站点可访问的相对路径 */
export function resolveMediaUrl(url: string | undefined | null): string {
  if (!url) return ''
  const trimmed = url.trim()
  if (!trimmed) return ''

  const localPrefixes = [
    'http://localhost:5000',
    'http://127.0.0.1:5000',
    'https://localhost:5000',
    'https://127.0.0.1:5000',
  ]
  for (const prefix of localPrefixes) {
    if (trimmed.startsWith(prefix)) {
      return trimmed.slice(prefix.length) || '/'
    }
  }

  return trimmed
}
