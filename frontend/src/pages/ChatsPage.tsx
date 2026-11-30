import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { getChats } from '../api/chats'
import type { ChatRoom } from '../types/chat'

function ChatsPage() {
  const [chats, setChats] = useState<ChatRoom[]>([])
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    getChats()
      .then(setChats)
      .catch((err) => setError(err instanceof Error ? err.message : 'Failed to load chats'))
      .finally(() => setLoading(false))
  }, [])

  if (loading) return <p>Loading...</p>
  if (error) return <p>{error}</p>

  return (
    <div>
      <h1>Chats</h1>
      {chats.length === 0 && <p>No chats yet.</p>}
      {chats.map((chat) => (
        <Link key={chat.id} to={`/chat/${chat.id}`}>
          <div>
            <strong>{chat.title}</strong>
            {chat.unreadCount > 0 && <span> ({chat.unreadCount})</span>}
            <div>{chat.lastMessageContent ?? 'No messages yet'}</div>
          </div>
        </Link>
      ))}
    </div>
  )
}

export default ChatsPage