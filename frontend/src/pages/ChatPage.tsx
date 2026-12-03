import type { HubConnection } from '@microsoft/signalr'
import { useEffect, useRef, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { getChats, markAsRead } from '../api/chats'
import { createChatConnection } from '../api/hub'
import { getMessages } from '../api/messages'
import { getCurrentUserId } from '../api/tokenStorage'
import { ChatType, MessageType } from '../types/enums'
import type { Message, SendMessageRequest } from '../types/message'

function errorText(err: unknown): string {
  return err instanceof Error ? err.message : 'Something went wrong'
}

function mergeMessages(current: Message[], incoming: Message[]): Message[] {
  const byId = new Map(current.map((m) => [m.id, m]))
  incoming.forEach((m) => byId.set(m.id, m))
  return [...byId.values()].sort(
    (a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime(),
  )
}

function ChatPage() {
  const { id } = useParams<{ id: string }>()
  const [messages, setMessages] = useState<Message[]>([])
  const [title, setTitle] = useState('')
  const [chatType, setChatType] = useState<ChatType | null>(null)
  const [text, setText] = useState('')
  const [error, setError] = useState('')
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const connectionRef = useRef<HubConnection | null>(null)
  const bottomRef = useRef<HTMLDivElement>(null)
  const lastMarkedRef = useRef<string | null>(null)
  const myId = getCurrentUserId()

  useEffect(() => {
    if (!id) return
    let cancelled = false

    getChats()
      .then((chats) => {
        const chat = chats.find((c) => c.id === id)
        if (!cancelled && chat) {
          setTitle(chat.title)
          setChatType(chat.type)
        }
      })
      .catch(() => {})

    getMessages(id)
      .then((history) => {
        if (!cancelled) setMessages((current) => mergeMessages(current, history))
      })
      .catch((err) => {
        if (!cancelled) setError(errorText(err))
      })

    const connection = createChatConnection()
    connectionRef.current = connection

    connection.on('ReceiveMessage', (message: Message) => {
      if (message.chatRoomId === id) {
        setMessages((current) => mergeMessages(current, [message]))
      }
    })

    connection
      .start()
      .then(() => connection.invoke('JoinChat', id))
      .catch((err) => {
        if (!cancelled) setError(errorText(err))
      })

    return () => {
      cancelled = true
      connection.off('ReceiveMessage')
      connection.stop()
    }
  }, [id])

  useEffect(() => {
    bottomRef.current?.scrollIntoView({ behavior: 'smooth' })
  }, [messages])

  useEffect(() => {
    if (!id || messages.length === 0) return
    const last = messages[messages.length - 1]
    if (lastMarkedRef.current === last.id) return
    lastMarkedRef.current = last.id
    markAsRead(id, last.id).catch(() => {})
  }, [messages, id])

  async function handleSend(e: React.FormEvent) {
    e.preventDefault()
    const content = text.trim()
    const connection = connectionRef.current
    if (!content || !id || !connection) return

    const request: SendMessageRequest = {
      chatRoomId: id,
      type: MessageType.Text,
      content,
    }

    setError('')
    try {
      await connection.invoke('SendMessage', crypto.randomUUID(), request)
      setText('')
    } catch (err) {
      setError(errorText(err))
    }
  }

  const isGroup = chatType === ChatType.Group

  return (
    <div className="chat">
      <header className="chat-header">
        <Link to="/" className="back-link">
          ←
        </Link>
        {isGroup ? (
          <Link to={`/chat/${id}/members`} className="chat-header-link">
            <div className="avatar avatar-small">{title.charAt(0)}</div>
            <strong>{title}</strong>
            <span className="chat-header-hint">Members ›</span>
          </Link>
        ) : (
          <>
            <div className="avatar avatar-small">{title.charAt(0)}</div>
            <strong>{title}</strong>
          </>
        )}
      </header>

      {error && <p className="error">{error}</p>}

      <div className="messages">
        {messages.map((m) => {
          const mine = m.senderId === myId
          return (
            <div
              key={m.id}
              className={`msg ${mine ? 'mine' : 'theirs'}${selectedId === m.id ? ' show-time' : ''}`}
              onClick={() => setSelectedId(selectedId === m.id ? null : m.id)}
            >
              {!mine && isGroup && (
                <small className="msg-sender">{m.senderName}</small>
              )}
              <div className="bubble">
                {m.type === MessageType.Text
                  ? m.content
                  : m.type === MessageType.Image
                    ? '[Image]'
                    : '[Audio]'}
              </div>
              <small className="msg-time">
                {new Date(m.createdAt).toLocaleTimeString([], {
                  hour: '2-digit',
                  minute: '2-digit',
                })}
              </small>
            </div>
          )
        })}
        <div ref={bottomRef} />
      </div>

      <form className="chat-input" onSubmit={handleSend}>
        <input
          placeholder="Type a message"
          value={text}
          onChange={(e) => setText(e.target.value)}
        />
        <button type="submit">Send</button>
      </form>
    </div>
  )
}

export default ChatPage