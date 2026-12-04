import { apiFetch } from './client'

export interface PushSubscriptionPayload {
  endpoint: string
  p256dh: string
  auth: string
}

export async function getPublicKey(): Promise<string> {
  const result = await apiFetch<{ publicKey: string }>('/api/push/public-key')
  return result.publicKey
}

export function subscribePush(payload: PushSubscriptionPayload): Promise<void> {
  return apiFetch<void>('/api/push/subscribe', {
    method: 'POST',
    body: JSON.stringify(payload),
  })
}

export function unsubscribePush(endpoint: string): Promise<void> {
  return apiFetch<void>('/api/push/unsubscribe', {
    method: 'POST',
    body: JSON.stringify({ endpoint }),
  })
}