export function getAccessToken(): string | null {
  return localStorage.getItem('accessToken')
}
export function getRefreshToken(): string | null {
    return localStorage.getItem('refreshToken')
}
export function saveTokens(accessToken: string, refreshToken: string): void {
  localStorage.setItem('accessToken', accessToken)
  localStorage.setItem('refreshToken', refreshToken)
}

export function clearTokens(): void {
  localStorage.removeItem('accessToken')
  localStorage.removeItem('refreshToken')
}
export function getCurrentUserId(): string | null {
  const token = getAccessToken()
  if (!token) return null
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/')
    const payload = JSON.parse(atob(base64))
    return (
      payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier'] ??
      payload.nameid ??
      payload.sub ??
      null
    )
  } catch {
    return null
  }
}