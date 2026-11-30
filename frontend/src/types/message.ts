import type { MessageType } from './enums'
export interface Message {
  id: string
  chatRoomId: string
  senderId: string
  senderName: string
  type: number
  content: string | null
  mediaUrl: string | null
  durationMs: number | null
  createdAt: string
}
export interface SendMessageRequest {
  chatRoomId: string
  type: MessageType
  content?: string | null
  mediaId?: string | null
  durationMs?: number | null
}