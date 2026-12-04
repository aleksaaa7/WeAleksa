import type { HubConnection } from '@microsoft/signalr'
import { useEffect, useRef, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { getChats, markAsRead } from '../api/chats'
import { createChatConnection } from '../api/hub'
import { uploadMedia } from '../api/media'
import { getMessages } from '../api/messages'
import { getCurrentUserId } from '../api/tokenStorage'
import { CloseIcon, ImageIcon, MicIcon } from '../components/Icons'
import VoicePlayer from '../components/VoicePlayer'
import { useAudioRecorder } from '../hooks/useAudioRecorder'
import { ChatType, MessageType } from '../types/enums'
import type { Message, SendMessageRequest } from '../types/message'
import { resizeImage } from '../utils/images'

function errorText(err: unknown): string {
  if (err instanceof DOMException && err.name === 'NotAllowedError') {
    return 'Microphone permission was denied'
  }
  if (err instanceof DOMException && err.name === 'NotFoundError') {
    return 'No microphone found'
  }
  return err instanceof Error ? err.message : 'Something went wrong'
}

function formatDuration(totalSeconds: number): string {
  const m = Math.floor(totalSeconds / 60)
  const s = totalSeconds % 60
  return `${m}:${s.toString().padStart(2, '0')}`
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
  const [uploading, setUploading] = useState(false)
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const connectionRef = useRef<HubConnection | null>(null)
  const bottomRef = useRef<HTMLDivElement>(null)
  const fileRef = useRef<HTMLInputElement>(null)
  const lastMarkedRef = useRef<string | null>(null)
  const recorder = useAudioRecorder()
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

  async function sendRequest(request: SendMessageRequest) {
    const connection = connectionRef.current
    if (!connection) throw new Error('Not connected yet')
    await connection.invoke('SendMessage', crypto.randomUUID(), request)
  }

  async function handleSend(e: React.FormEvent) {
    e.preventDefault()
    const content = text.trim()
    if (!content || !id) return

    setError('')
    try {
      await sendRequest({ chatRoomId: id, type: MessageType.Text, content })
      setText('')
    } catch (err) {
      setError(errorText(err))
    }
  }

  async function handlePhoto(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0]
    e.target.value = ''
    if (!file || !id) return

    setError('')
    setUploading(true)
    try {
      const blob = await resizeImage(file)
      const media = await uploadMedia(blob, 'photo.jpg')
      await sendRequest({ chatRoomId: id, type: media.type, mediaId: media.mediaId })
    } catch (err) {
      setError(errorText(err))
    } finally {
      setUploading(false)
    }
  }

  async function startRecording() {
    setError('')
    try {
      await recorder.start()
    } catch (err) {
      setError(errorText(err))
    }
  }

  async function sendRecording() {
    const result = await recorder.stop()
    if (!result || !id) return

    setUploading(true)
    try {
      const media = await uploadMedia(result.blob, 'voice')
      await sendRequest({
        chatRoomId: id,
        type: media.type,
        mediaId: media.mediaId,
        durationMs: result.durationMs,
      })
    } catch (err) {
      setError(errorText(err))
    } finally {
      setUploading(false)
    }
  }

  function renderContent(m: Message) {
    if (m.type === MessageType.Text) return m.content

    if (m.type === MessageType.Image) {
      if (!m.mediaUrl) return '[Image]'
      return (
        <a href={m.mediaUrl} target="_blank" rel="noreferrer">
          <img
            className="msg-image"
            src={m.mediaUrl}
            alt="Photo"
            onLoad={() => bottomRef.current?.scrollIntoView()}
          />
        </a>
      )
    }

    if (!m.mediaUrl) return '[Audio]'
    return <VoicePlayer src={m.mediaUrl} durationMs={m.durationMs} seed={m.id} />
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
              <div
                className={`bubble${
                  m.type === MessageType.Text
                    ? ''
                    : m.type === MessageType.Image
                      ? ' media'
                      : ' voice'
                }`}
              >
                {renderContent(m)}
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

      {recorder.recording ? (
        <div className="chat-input">
          <button
            type="button"
            className="icon-btn icon-ghost"
            onClick={recorder.cancel}
            aria-label="Cancel recording"
            title="Cancel recording"
          >
            <CloseIcon />
          </button>
          <div className="rec-status">
            <span className="rec-dot" />
            {formatDuration(recorder.seconds)}
          </div>
          <button type="button" onClick={sendRecording}>
            Send
          </button>
        </div>
      ) : (
        <form className="chat-input" onSubmit={handleSend}>
          <input
            ref={fileRef}
            type="file"
            accept="image/*"
            className="file-hidden"
            onChange={handlePhoto}
          />
          <button
            type="button"
            className="icon-btn icon-plain"
            onClick={() => fileRef.current?.click()}
            disabled={uploading}
            aria-label="Send photo"
            title="Send photo"
          >
            <ImageIcon />
          </button>
          <button
            type="button"
            className="icon-btn icon-plain"
            onClick={startRecording}
            disabled={uploading}
            aria-label="Record voice message"
            title="Record voice message"
          >
            <MicIcon />
          </button>
          <input
            placeholder={uploading ? 'Sending...' : 'Type a message'}
            value={text}
            onChange={(e) => setText(e.target.value)}
          />
          <button type="submit">Send</button>
        </form>
      )}
    </div>
  )
}

export default ChatPage