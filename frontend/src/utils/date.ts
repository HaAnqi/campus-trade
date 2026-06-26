/** 将 API 返回的无时区 UTC 时间字符串解析为本地 Date */
export function parseApiDate(value: string): Date {
  const trimmed = value.trim()
  if (!trimmed) return new Date(NaN)
  if (/[zZ]$/.test(trimmed) || /[+-]\d{2}:\d{2}$/.test(trimmed)) {
    return new Date(trimmed)
  }
  return new Date(`${trimmed}Z`)
}

export function formatApiDateTime(
  value: string,
  options: Intl.DateTimeFormatOptions = {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  },
): string {
  const date = parseApiDate(value)
  if (Number.isNaN(date.getTime())) return '—'
  return date.toLocaleString('zh-CN', options)
}

export function formatApiTime(value: string): string {
  return formatApiDateTime(value, {
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  })
}

export function formatApiDate(value: string): string {
  return formatApiDateTime(value, {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  })
}
