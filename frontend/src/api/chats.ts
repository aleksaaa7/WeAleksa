import type { ChatMember, ChatRoom } from '../types/chat'
import { ChatType } from '../types/enums'
import { apiFetch } from './client'

export function getChats(): Promise<ChatRoom[]> {
  return apiFetch<ChatRoom[]>('/api/chat')
}

export function createDirectChat(otherUserId: string): Promise<ChatRoom> {
  return apiFetch<ChatRoom>(`/api/chat/direct/${otherUserId}`, {
    method: 'POST',
  })
}

export function createGroupChat(
  title: string,
  memberIds: string[],
): Promise<ChatRoom> {
  return apiFetch<ChatRoom>('/api/chat/group', {
    method: 'POST',
    body: JSON.stringify({ type: ChatType.Group, title, memberIds }),
  })
}

export function markAsRead(chatId: string, messageId: string): Promise<void> {
  return apiFetch<void>(`/api/chat/${chatId}/read`, {
    method: 'POST',
    body: JSON.stringify({ messageId }),
  })
}

export function getMembers(chatId: string): Promise<ChatMember[]> {
  return apiFetch<ChatMember[]>(`/api/chat/${chatId}/members`)
}

export function addMember(chatId: string, userId: string): Promise<ChatMember> {
  return apiFetch<ChatMember>(`/api/chat/${chatId}/members`, {
    method: 'POST',
    body: JSON.stringify({ userId }),
  })
}

export function removeMember(chatId: string, userId: string): Promise<void> {
  return apiFetch<void>(`/api/chat/${chatId}/members/${userId}`, {
    method: 'DELETE',
  })
}