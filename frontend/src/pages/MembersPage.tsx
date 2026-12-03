import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { addMember, getMembers, removeMember } from '../api/chats'
import { getContacts } from '../api/contacts'
import { getCurrentUserId } from '../api/tokenStorage'
import { CloseIcon, PlusIcon } from '../components/Icons'
import type { ChatMember } from '../types/chat'
import type { Contact } from '../types/contact'
import { ChatMemberRole } from '../types/enums'

function errorText(err: unknown): string {
  return err instanceof Error ? err.message : 'Something went wrong'
}

function MembersPage() {
  const { id } = useParams<{ id: string }>()
  const chatId = id ?? ''
  const [members, setMembers] = useState<ChatMember[]>([])
  const [contacts, setContacts] = useState<Contact[]>([])
  const [error, setError] = useState('')
  const [version, setVersion] = useState(0)
  const myId = getCurrentUserId()

  const amDon = members.some(
    (m) => m.userId === myId && m.role === ChatMemberRole.Don,
  )
  const addable = contacts.filter(
    (c) => !members.some((m) => m.userId === c.contactUserId),
  )

  useEffect(() => {
    if (!chatId) return
    Promise.all([getMembers(chatId), getContacts()])
      .then(([memberList, contactList]) => {
        setMembers(memberList)
        setContacts(contactList)
      })
      .catch((err) => setError(errorText(err)))
  }, [chatId, version])

  async function run(action: () => Promise<unknown>) {
    setError('')
    try {
      await action()
      setVersion((v) => v + 1)
    } catch (err) {
      setError(errorText(err))
    }
  }

  return (
    <div className="page">
      <header className="chat-header">
        <Link to={`/chat/${chatId}`} className="back-link">
          ←
        </Link>
        <strong>Members ({members.length})</strong>
      </header>

      <main className="page-content">
        {error && <p className="notice error">{error}</p>}

        {members.map((m) => (
          <div key={m.userId} className="chat-row">
            <div className="avatar">{m.displayName.charAt(0)}</div>
            <div className="chat-row-body">
              <div className="chat-row-title">
                {m.displayName}
                {m.userId === myId && ' (you)'}
              </div>
              <div className="chat-row-last">@{m.userName}</div>
            </div>
            {m.role === ChatMemberRole.Don && <span className="tag">Owner</span>}
            {amDon && m.role !== ChatMemberRole.Don && (
              <button
                className="icon-btn icon-ghost"
                onClick={() => run(() => removeMember(chatId, m.userId))}
                aria-label="Remove from group"
                title="Remove from group"
              >
                <CloseIcon />
              </button>
            )}
          </div>
        ))}

        {amDon && (
          <>
            <h2 className="section-title">Add friends</h2>
            {addable.length === 0 && (
              <p className="empty">All your friends are already in this group.</p>
            )}
            {addable.map((c) => (
              <div key={c.id} className="chat-row">
                <div className="avatar">{c.displayName.charAt(0)}</div>
                <div className="chat-row-body">
                  <div className="chat-row-title">{c.displayName}</div>
                  <div className="chat-row-last">@{c.userName}</div>
                </div>
                <button
                  className="icon-btn"
                  onClick={() => run(() => addMember(chatId, c.contactUserId))}
                  aria-label="Add to group"
                  title="Add to group"
                >
                  <PlusIcon />
                </button>
              </div>
            ))}
          </>
        )}
      </main>
    </div>
  )
}

export default MembersPage