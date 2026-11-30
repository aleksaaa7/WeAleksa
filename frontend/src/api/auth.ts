import type { AuthResponse, LoginRequest, RegisterRequest } from '../types/auth'
import { apiFetch } from './client'
import { saveTokens } from './tokenStorage'

export async function login(request: LoginRequest): Promise<AuthResponse> {
  const data = await apiFetch<AuthResponse>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify(request),
  })
  saveTokens(data.accessToken, data.refreshToken)
  return data
}
export async function register(request: RegisterRequest): Promise<AuthResponse>{
    const data = await apiFetch<AuthResponse>('/api/auth/register',{
        method: 'POST',
        body:JSON.stringify(request)
    })
    saveTokens(data.accessToken,data.refreshToken)
    return data
}