import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getChats } from '../api/chats'
import { createChatConnection } from '../api/hub'
import { getCurrentUserId } from '../api/tokenStorage'
import NavBar from '../components/NavBar'
import NotificationsToggle from '../components/NotificationsToggle'
import type { ChatRoom } from '../types/chat'
import { MessageType } from '../types/enums'
import type { Message } from '../types/message'

function formatTime(iso: string | null): string {
  if (!iso) return ''
  const date = new Date(iso)
  const sameDay = date.toDateString() === new Date().toDateString()
  return sameDay
    ? date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
    : date.toLocaleDateString([], { day: '2-digit', month: '2-digit' })
}

function sortChats(chats: ChatRoom[]): ChatRoom[] {
  const time = (c: ChatRoom) => (c.lastMessageAt ? new Date(c.lastMessageAt).getTime() : 0)
  return [...chats].sort((a, b) => time(b) - time(a))
}

function ChatsPage() {
  const [chats, setChats] = useState<ChatRoom[]>([])
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)
  const myId = getCurrentUserId()

  useEffect(() => {
    getChats()
      .then(setChats)
      .catch((err) =>
        setError(err instanceof Error ? err.message : 'Failed to load chats'),
      )
      .finally(() => setLoading(false))
  }, [])

  const chatIds = chats.map((c) => c.id).join(',')

  useEffect(() => {
    if (!chatIds) return
    const ids = chatIds.split(',')

    const connection = createChatConnection()

    connection.on('ReceiveMessage', (message: Message) => {
      setChats((current) => {
        if (!current.some((c) => c.id === message.chatRoomId)) return current

        const updated = current.map((c) =>
          c.id === message.chatRoomId
            ? {
                ...c,
                lastMessageContent:
                  message.type === MessageType.Text
                    ? (message.content ?? '')
                    : '[media]',
                lastMessageAt: message.createdAt,
                unreadCount:
                  message.senderId === myId ? c.unreadCount : c.unreadCount + 1,
              }
            : c,
        )
        return sortChats(updated)
      })
    })

    connection
      .start()
      .then(() =>
        Promise.allSettled(ids.map((id) => connection.invoke('JoinChat', id))),
      )
      .catch(() => {})

    return () => {
      connection.off('ReceiveMessage')
      connection.stop()
    }
  }, [chatIds, myId])

  return (
    <div className="page">
      <header className="page-header">
        <div className="header-left">
          <NotificationsToggle />
        </div>
        <h1>Chats</h1>
        <Link to="/group/new" className="header-action">
          +
        </Link>
      </header>

      <main className="page-content">
        {loading && <p className="empty">Loading...</p>}
        {error && <p className="notice error">{error}</p>}
        {!loading && !error && chats.length === 0 && (
          <p className="empty">No chats yet. Add a friend in Contacts to start.</p>
        )}

        {chats.map((chat) => (
          <Link key={chat.id} to={`/chat/${chat.id}`} className="chat-row">
            <div className="avatar">{chat.title.charAt(0)}</div>
            <div className="chat-row-body">
              <div className="chat-row-top">
                <span className="chat-row-title">{chat.title}</span>
                <span className="chat-row-time">
                  {formatTime(chat.lastMessageAt)}
                </span>
              </div>
              <div className="chat-row-bottom">
                <span className="chat-row-last">
                  {chat.lastMessageContent ?? 'No messages yet'}
                </span>
                {chat.unreadCount > 0 && (
                  <span className="badge">{chat.unreadCount}</span>
                )}
              </div>
            </div>
          </Link>
        ))}
      </main>

      <NavBar />
    </div>
  )
}

export default ChatsPage