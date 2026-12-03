import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { createGroupChat } from '../api/chats'
import { getContacts } from '../api/contacts'
import type { Contact } from '../types/contact'

function errorText(err: unknown): string {
  return err instanceof Error ? err.message : 'Something went wrong'
}

function NewGroupPage() {
  const [contacts, setContacts] = useState<Contact[]>([])
  const [selected, setSelected] = useState<string[]>([])
  const [title, setTitle] = useState('')
  const [error, setError] = useState('')
  const [loading, setLoading] = useState(false)
  const navigate = useNavigate()

  useEffect(() => {
    getContacts()
      .then(setContacts)
      .catch((err) => setError(errorText(err)))
  }, [])

  function toggle(userId: string) {
    setSelected((current) =>
      current.includes(userId)
        ? current.filter((x) => x !== userId)
        : [...current, userId],
    )
  }

  async function handleCreate(e: React.FormEvent) {
    e.preventDefault()
    const name = title.trim()
    if (!name) {
      setError('Give the group a name')
      return
    }
    if (selected.length < 2) {
      setError('Pick at least 2 friends')
      return
    }

    setError('')
    setLoading(true)
    try {
      const chat = await createGroupChat(name, selected)
      navigate(`/chat/${chat.id}`)
    } catch (err) {
      setError(errorText(err))
    } finally {
      setLoading(false)
    }
  }

  return (
    <form className="page" onSubmit={handleCreate}>
      <header className="chat-header">
        <Link to="/" className="back-link">
          ←
        </Link>
        <strong>New group</strong>
      </header>

      <main className="page-content">
        <div className="add-form">
          <input
            placeholder="Group name"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
          />
        </div>

        <h2 className="section-title">Pick friends ({selected.length})</h2>
        {contacts.length === 0 && (
          <p className="empty">Add friends in Contacts first.</p>
        )}
        {contacts.map((c) => (
          <label key={c.id} className="chat-row">
            <div className="avatar">{c.displayName.charAt(0)}</div>
            <div className="chat-row-body">
              <div className="chat-row-title">{c.displayName}</div>
              <div className="chat-row-last">@{c.userName}</div>
            </div>
            <input
              type="checkbox"
              checked={selected.includes(c.contactUserId)}
              onChange={() => toggle(c.contactUserId)}
            />
          </label>
        ))}

        {error && <p className="notice error">{error}</p>}
      </main>

      <div className="page-footer">
        <button type="submit" disabled={loading}>
          {loading ? 'Creating...' : 'Create group'}
        </button>
      </div>
    </form>
  )
}

export default NewGroupPage