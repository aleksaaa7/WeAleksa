import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr'
import { getAccessToken } from './tokenStorage'

const API_URL = import.meta.env.VITE_API_URL

export function createChatConnection() {
  return new HubConnectionBuilder()
    .withUrl(`${API_URL}/hubs/chat`, {
      accessTokenFactory: () => getAccessToken() ?? '',
    })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.Warning)
    .build()
}