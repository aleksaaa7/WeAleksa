import type { AuthResponse } from '../types/auth'
import {
  clearTokens,
  getAccessToken,
  getRefreshToken,
  saveTokens,
} from './tokenStorage'

const API_URL = import.meta.env.VITE_API_URL

async function tryRefresh(): Promise<boolean> {
  const refreshToken = getRefreshToken()
  if (!refreshToken) return false

  const response = await fetch(`${API_URL}/api/auth/refresh`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ refreshToken }),
  })
  if (!response.ok) return false

  const data: AuthResponse = await response.json()
  saveTokens(data.accessToken, data.refreshToken)
  return true
}

export async function apiFetch<T>(
  path: string,
  options: RequestInit = {},
  retry = true,
): Promise<T> {
  const token = getAccessToken()
  const isForm = options.body instanceof FormData

  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: {
      ...(isForm ? {} : { 'Content-Type': 'application/json' }),
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options.headers,
    },
  })

  if (response.status === 401 && retry && (await tryRefresh())) {
    return apiFetch<T>(path, options, false)
  }

  if (!response.ok) {
    if (response.status === 401) clearTokens()
    const body = await response.json().catch(() => null)
    throw new Error(body?.error ?? 'Something went wrong')
  }

  const text = await response.text()
  return (text ? JSON.parse(text) : undefined) as T
}