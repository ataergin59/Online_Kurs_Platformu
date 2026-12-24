// API ile konuşan küçük fetch sarmalayıcısı. JWT varsa Authorization başlığına eklenir.
const TOKEN_KEY = 'ok_token'
// Yayında API ayrı bir sunucudadır; geliştirmede boş kalır ve Vite vekil sunucusu kullanılır.
export const API_BASE = import.meta.env.VITE_API_URL ?? ''

export const tokenStore = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: (token) => localStorage.setItem(TOKEN_KEY, token),
  clear: () => localStorage.removeItem(TOKEN_KEY),
}

/** API'den dönen hata. fieldErrors: { alanAdi: ["mesaj", ...] } */
export class ApiError extends Error {
  constructor(status, message, fieldErrors = {}) {
    super(message)
    this.status = status
    this.fieldErrors = fieldErrors
  }
}

const DEFAULT_MESSAGES = {
  400: 'Gönderilen bilgiler geçersiz.',
  401: 'Bu işlem için giriş yapmalısınız.',
  403: 'Bu işlem için yetkiniz yok.',
  404: 'Aradığınız kayıt bulunamadı.',
  409: 'Bu kayıt zaten mevcut.',
  429: 'Çok fazla deneme yapıldı. Biraz bekleyip yeniden deneyin.',
  500: 'Sunucuda beklenmeyen bir hata oluştu.',
}

// ASP.NET alan adları PascalCase gelebilir; formlarda camelCase kullanıyoruz.
const camel = (key) => key.replace(/^\$\./, '').replace(/^./, (c) => c.toLowerCase())

let onUnauthorized = () => {}
export const setUnauthorizedHandler = (fn) => { onUnauthorized = fn }

// Ücretsiz sunucu bir süre kullanılmayınca uykuya geçer; ilk istek uzun sürerse kullanıcı bilgilendirilir.
const SLOW_AFTER_MS = 4000
let slowCount = 0
let onSlowChange = () => {}
export const setSlowHandler = (fn) => { onSlowChange = fn }

async function fetchWithSlowNotice(url, options) {
  let slow = false
  const timer = setTimeout(() => {
    slow = true
    slowCount += 1
    onSlowChange(true)
  }, SLOW_AFTER_MS)
  try {
    return await fetch(url, options)
  } finally {
    clearTimeout(timer)
    if (slow) {
      slowCount -= 1
      onSlowChange(slowCount > 0)
    }
  }
}

export async function api(path, { method = 'GET', body, query } = {}) {
  let url = `${API_BASE}/api${path}`
  if (query) {
    const params = new URLSearchParams()
    Object.entries(query).forEach(([k, v]) => {
      if (v !== undefined && v !== null && v !== '') params.append(k, v)
    })
    const qs = params.toString()
    if (qs) url += `?${qs}`
  }

  const headers = { Accept: 'application/json' }
  if (body !== undefined) headers['Content-Type'] = 'application/json'
  const token = tokenStore.get()
  if (token) headers.Authorization = `Bearer ${token}`

  let res
  try {
    res = await fetchWithSlowNotice(url, { method, headers, body: body !== undefined ? JSON.stringify(body) : undefined })
  } catch {
    throw new ApiError(0, 'Sunucuya ulaşılamadı. İnternet bağlantınızı kontrol edin.')
  }

  if (res.status === 204) return null
  const isJson = res.headers.get('content-type')?.includes('json')
  const data = isJson ? await res.json() : null

  if (!res.ok) {
    if (res.status === 401 && token) onUnauthorized()
    const fieldErrors = {}
    if (data?.errors) {
      Object.entries(data.errors).forEach(([k, msgs]) => { fieldErrors[camel(k)] = msgs })
    }
    // ASP.NET'in standart İngilizce başlıkları ("Not Found" vb.) yerine Türkçe mesaj gösterilir.
    const generic = !data?.title || data.title.startsWith('One or more') || /^[A-Za-z ]+$/.test(data.title)
    const title = generic ? null : data.title
    throw new ApiError(res.status, title ?? DEFAULT_MESSAGES[res.status] ?? 'Bir hata oluştu.', fieldErrors)
  }
  return data
}
