import type { ChatRoom } from '../types/chat'
import { apiFetch } from './client'

export function getChats(): Promise<ChatRoom[]> {
  return apiFetch<ChatRoom[]>('/api/chat')
}
export function createDirectChat(otherUserId: string): Promise<ChatRoom> {
  return apiFetch<ChatRoom>(`/api/chat/direct/${otherUserId}`, {
    method: 'POST',
  })
}