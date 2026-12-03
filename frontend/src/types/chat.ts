import type { ChatMemberRole, ChatType } from './enums'

export interface ChatRoom {
  id: string
  title: string
  type: ChatType
  memberCount: number
  lastMessageContent: string | null
  lastMessageAt: string | null
  unreadCount: number
}

export interface ChatMember {
  userId: string
  userName: string
  displayName: string
  avatarUrl: string | null
  role: ChatMemberRole
}