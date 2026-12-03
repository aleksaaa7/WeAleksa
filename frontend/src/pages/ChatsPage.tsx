import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getChats } from '../api/chats'
import NavBar from '../components/NavBar'
import type { ChatRoom } from '../types/chat'

function formatTime(iso: string | null): string {
  if (!iso) return ''
  const date = new Date(iso)
  const sameDay = date.toDateString() === new Date().toDateString()
  return sameDay
    ? date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })
    : date.toLocaleDateString([], { day: '2-digit', month: '2-digit' })
}

function ChatsPage() {
  const [chats, setChats] = useState<ChatRoom[]>([])
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    getChats()
      .then(setChats)
      .catch((err) =>
        setError(err instanceof Error ? err.message : 'Failed to load chats'),
      )
      .finally(() => setLoading(false))
  }, [])

  return (
    <div className="page">
      <header className="page-header">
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