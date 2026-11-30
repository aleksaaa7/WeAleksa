import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { createDirectChat } from '../api/chats'
import {
    acceptRequest,
    getContacts,
    getIncomingRequests,
    removeContact,
    sendRequest,
} from '../api/contacts'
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
    <div>
      <nav>
        <Link to="/">Chats</Link> | <Link to="/contacts">Contacts</Link>
      </nav>

      <h1>Contacts</h1>

      <form onSubmit={handleAdd}>
        <input
          placeholder="Friend's username"
          value={userName}
          onChange={(e) => setUserName(e.target.value)}
        />
        <button type="submit">Send request</button>
      </form>

      {error && <p>{error}</p>}
      {message && <p>{message}</p>}

      <h2>Requests</h2>
      {requests.length === 0 && <p>No incoming requests.</p>}
      {requests.map((r) => (
        <div key={r.id}>
          {r.displayName} (@{r.userName}){' '}
          <button onClick={() => run(() => acceptRequest(r.id), 'Accepted')}>
            Accept
          </button>{' '}
          <button onClick={() => run(() => removeContact(r.id), 'Declined')}>
            Decline
          </button>
        </div>
      ))}

      <h2>Your contacts</h2>
      {contacts.length === 0 && <p>No contacts yet.</p>}
      {contacts.map((c) => (
        <div key={c.id}>
          {c.displayName} (@{c.userName}){' '}
          <button onClick={() => startChat(c.contactUserId)}>Chat</button>{' '}
          <button onClick={() => run(() => removeContact(c.id), 'Removed')}>
            Remove
          </button>
        </div>
      ))}
    </div>
  )
}

export default ContactsPage