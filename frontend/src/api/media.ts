import type { MessageType } from '../types/enums'
import { apiFetch } from './client'

export interface MediaUpload {
  mediaId: string
  type: MessageType
}

export function uploadMedia(file: Blob, fileName: string): Promise<MediaUpload> {
  const form = new FormData()
  form.append('file', file, fileName)
  return apiFetch<MediaUpload>('/api/media', { method: 'POST', body: form })
}