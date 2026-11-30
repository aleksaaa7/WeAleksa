import type { Contact } from '../types/contact'
import { apiFetch } from './client'

export function getContacts(): Promise<Contact[]> {
  return apiFetch<Contact[]>('/api/contact')
}

export function getIncomingRequests(): Promise<Contact[]> {
  return apiFetch<Contact[]>('/api/contact/requests')
}

export function sendRequest(userName: string): Promise<Contact> {
  return apiFetch<Contact>('/api/contact', {
    method: 'POST',
    body: JSON.stringify({ userName }),
  })
}

export function acceptRequest(contactId: string): Promise<Contact> {
  return apiFetch<Contact>(`/api/contact/${contactId}/accept`, {
    method: 'POST',
  })
}

export function removeContact(contactId: string): Promise<void> {
  return apiFetch<void>(`/api/contact/${contactId}`, {
    method: 'DELETE',
  })
}