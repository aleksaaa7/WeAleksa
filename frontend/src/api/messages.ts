import type { Message } from '../types/message'
import { apiFetch } from './client'

export function getMessages(
  chatRoomId: string,
  beforeMessageId?: string,
  limit = 50,
): Promise<Message[]> {
  const params = new URLSearchParams({ limit: String(limit) })
  if (beforeMessageId) params.set('beforeMessageId', beforeMessageId)
  return apiFetch<Message[]>(`/api/message/${chatRoomId}?${params}`)
}