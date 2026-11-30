export interface ChatRoom {
  id: string
  title: string
  type: number
  memberCount: number
  lastMessageContent: string | null
  lastMessageAt: string | null
  unreadCount: number
}