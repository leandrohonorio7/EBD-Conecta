export type Membership = {
  churchId: string
  churchName: string
  role: 'Student' | 'Teacher' | 'Admin' | 'Pastor' | 'Superintendente' | 'SystemAdmin'
  classId?: string | null
  className?: string | null
}

export type AuthUser = {
  id: string
  displayName: string
  email: string
  photoUrl?: string | null
  memberships: Membership[]
}

export type AuthSession = {
  accessToken: string
  refreshToken: string
  user: AuthUser
}

const key = 'ebdconecta.auth'

export function getSession(): AuthSession | null {
  const raw = localStorage.getItem(key)
  if (!raw) return null

  try {
    return JSON.parse(raw) as AuthSession
  } catch {
    localStorage.removeItem(key)
    return null
  }
}

export function saveSession(session: AuthSession) {
  localStorage.setItem(key, JSON.stringify(session))
}

export function clearSession() {
  localStorage.removeItem(key)
}

export function getApiBaseUrl() {
  return import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:8080'
}

export function getDeviceId() {
  const keyName = 'ebdconecta.deviceId'
  let value = localStorage.getItem(keyName)
  if (!value) {
    value = crypto.randomUUID()
    localStorage.setItem(keyName, value)
  }
  return value
}

export function getRequestHeaders(extra?: HeadersInit): Headers {
  const session = getSession()
  const headers = new Headers(extra)
  headers.set('Accept-Language', 'pt-BR')
  headers.set('X-Client-Version', '1.0.0')
  headers.set('X-Platform', 'web')
  headers.set('X-Device-Id', getDeviceId())
  headers.set('X-Correlation-Id', crypto.randomUUID())

  if (session) {
    headers.set('Authorization', `Bearer ${session.accessToken}`)
    const membership = session.user.memberships[0]
    if (membership) headers.set('X-Church-Id', membership.churchId)
  }

  return headers
}

export async function apiRequest<T>(path: string, options: RequestInit = {}): Promise<T> {
  const method = options.method ?? 'GET'
  const mutating = !['GET', 'HEAD'].includes(method.toUpperCase())
  const headers = getRequestHeaders(options.headers)
  if (mutating) headers.set('Idempotency-Key', crypto.randomUUID())
  if (options.body && !(options.body instanceof FormData)) {
    headers.set('Content-Type', 'application/json')
  }

  const response = await fetch(`${getApiBaseUrl()}${path}`, {
    ...options,
    headers
  })

  if (!response.ok) {
    let detail = 'Não foi possível concluir a operação.'
    try {
      const problem = await response.json() as { detail?: string; title?: string }
      detail = problem.detail ?? problem.title ?? detail
    } catch {
      detail = `Erro ${response.status}`
    }
    throw new Error(detail)
  }

  if (response.status === 204) return undefined as T
  return await response.json() as T
}
