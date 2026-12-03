import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { createDirectChat } from '../api/chats'
import {
  acceptRequest,
  getContacts,
  getIncomingRequests,
  removeContact,
  sendRequest,
} from '../api/contacts'
import { CloseIcon, MessageIcon, PlusIcon } from '../components/Icons'
import NavBar from '../components/NavBar'
import type { Contact } from '../types/contact'

function errorText(err: unknown): string {
  return err instanceof Error ? err.message : 'Something went wrong'
}

function ContactsPage() {
  const [contacts, setContacts] = useState<Contact[]>([])
  const [requests, setRequests] = useState<Contact[]>([])
  const [userName, setUserName] = useState('')
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')
  const [version, setVersion] = useState(0)
  const navigate = useNavigate()

  useEffect(() => {
    Promise.all([getContacts(), getIncomingRequests()])
      .then(([contactList, requestList]) => {
        setContacts(contactList)
        setRequests(requestList)
      })
      .catch((err) => setError(errorText(err)))
  }, [version])

  function refresh() {
    setVersion((v) => v + 1)
  }

  async function run(action: () => Promise<unknown>, okMessage: string) {
    setError('')
    setMessage('')
    try {
      await action()
      setMessage(okMessage)
      refresh()
    } catch (err) {
      setError(errorText(err))
    }
  }

  async function handleAdd(e: React.FormEvent) {
    e.preventDefault()
    const name = userName.trim()
    if (!name) return
    await run(() => sendRequest(name), 'Request sent')
    setUserName('')
  }

  async function startChat(contactUserId: string) {
    setError('')
    try {
      const chat = await createDirectChat(contactUserId)
      navigate(`/chat/${chat.id}`)
    } catch (err) {
      setError(errorText(err))
    }
  }

  return (
    <div className="page">
      <header className="page-header">
        <h1>Contacts</h1>
      </header>

      <main className="page-content">
        <form className="add-form" onSubmit={handleAdd}>
          <input
            placeholder="Add friend by username"
            autoCapitalize="none"
            value={userName}
            onChange={(e) => setUserName(e.target.value)}
          />
          <button
            type="submit"
            className="icon-btn"
            aria-label="Send friend request"
            title="Send friend request"
          >
            <PlusIcon />
          </button>
        </form>

        {error && <p className="notice error">{error}</p>}
        {message && <p className="notice ok">{message}</p>}

        {requests.length > 0 && (
          <>
            <h2 className="section-title">Requests</h2>
            {requests.map((r) => (
              <div key={r.id} className="chat-row">
                <div className="avatar">{r.displayName.charAt(0)}</div>
                <div className="chat-row-body">
                  <div className="chat-row-title">{r.displayName}</div>
                  <div className="chat-row-last">@{r.userName}</div>
                </div>
                <div className="row-actions">
                  <button
                    className="btn-small"
                    onClick={() => run(() => acceptRequest(r.id), 'Accepted')}
                  >
                    Accept
                  </button>
                  <button
                    className="btn-small btn-ghost"
                    onClick={() => run(() => removeContact(r.id), 'Declined')}
                  >
                    Decline
                  </button>
                </div>
              </div>
            ))}
          </>
        )}

        <h2 className="section-title">Your contacts</h2>
        {contacts.length === 0 && (
          <p className="empty">No contacts yet. Add a friend by username.</p>
        )}
        {contacts.map((c) => (
          <div key={c.id} className="chat-row">
            <div className="avatar">{c.displayName.charAt(0)}</div>
            <div className="chat-row-body">
              <div className="chat-row-title">{c.displayName}</div>
              <div className="chat-row-last">@{c.userName}</div>
            </div>
            <div className="row-actions">
              <button
                className="icon-btn"
                onClick={() => startChat(c.contactUserId)}
                aria-label="Message"
                title="Message"
              >
                <MessageIcon />
              </button>
              <button
                className="icon-btn icon-ghost"
                onClick={() => run(() => removeContact(c.id), 'Removed')}
                aria-label="Remove contact"
                title="Remove contact"
              >
                <CloseIcon />
              </button>
            </div>
          </div>
        ))}
      </main>

      <NavBar />
    </div>
  )
}

export default ContactsPage