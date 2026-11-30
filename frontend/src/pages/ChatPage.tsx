import type { HubConnection } from '@microsoft/signalr'
import { useEffect, useRef, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { createChatConnection } from '../api/hub'
import { getMessages } from '../api/messages'
import { getCurrentUserId } from '../api/tokenStorage'
import { MessageType } from '../types/enums'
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
  const [text, setText] = useState('')
  const [error, setError] = useState('')
  const connectionRef = useRef<HubConnection | null>(null)
  const bottomRef = useRef<HTMLDivElement>(null)
  const myId = getCurrentUserId()

  useEffect(() => {
    if (!id) return
    let cancelled = false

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

  return (
    <div>
      <nav>
        <Link to="/">← Chats</Link>
      </nav>

      {error && <p>{error}</p>}

      <div>
        {messages.map((m) => {
          const mine = m.senderId === myId
          return (
            <div key={m.id} style={{ textAlign: mine ? 'right' : 'left' }}>
              {!mine && <small>{m.senderName}</small>}
              <div>
                {m.type === MessageType.Text
                  ? m.content
                  : m.type === MessageType.Image
                    ? '[Image]'
                    : '[Audio]'}
              </div>
              <small>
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

      <form onSubmit={handleSend}>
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