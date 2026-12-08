# WeAleksa

**WeAleksa** is a private, invite-only messenger application inspired by China's WeChat. I built it for my small circle of friends. It brings together direct and group chats, voice messages, photos, live message delivery over SignalR, and push notifications, all in a web app that installs on a phone like a native app.

The name comes from *We*, as in WeChat, and *Aleksa*, my name. It is my own take on a messenger for the people I talk to every day.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Screenshots](#screenshots)
- [Running Locally](#running-locally)
- [CI and Monitoring](#ci-and-monitoring)
- [Request Flow](#request-flow)
- [License](#license)

---

## Overview

WeAleksa was envisioned as a lightweight, private take on WeChat: one place where a small group of friends can chat one-to-one or in groups, send photos and voice messages, and get notified instantly. Unlike public messengers, it is invite-only, so only people who have the invite code can create an account.

Registration requires an invite code, so only people who have received it can join. Any member can create a group and automatically becomes its owner, who is the only one allowed to add or remove members. Push notifications let users know about new messages even when the app is closed. WeAleksa is a progressive web app (PWA): it can be opened in any browser, or added to the home screen of a phone, where it runs full-screen like a native app and receives notifications.

Technically, WeAleksa is a full-stack project. The backend is a C# ASP.NET Core API structured with Clean Architecture, with real-time messaging over SignalR and PostgreSQL on Supabase for storage. The frontend is a React and TypeScript app built with Vite. Around the code, the project has a complete DevOps setup: Docker and Docker Compose for running the whole stack, a GitHub Actions CI pipeline that builds and checks every push, and Prometheus and Grafana for monitoring.


---

## Features

- **Invite code:** nobody can register without invite-code, so it stays private
- **Register and login:** accounts use JWT tokens for authentication
- **Direct and group chats:** whoever creates a group is its owner and the only one who can add or remove people
- **Live messages:** they show up the moment they're sent (SignalR)
- **Chat list:** updates by itself, with the last message and a counter for unread ones
- **Photos**
- **Voice messages:** voice messages you can record and play back in the chat
- **Encryption:** message text is stored encrypted in the database
- **Push notifications:** work on desktop and on the phone, even if the app is closed
- **PWA:** add it to the home screen and it opens like a normal app

---
## Architecture

<p align="center">
  <img src="docs/architecture.png" alt="WeAleksa architecture" width="900">
</p>

The app runs as four containers started with Docker Compose. **web** is nginx serving the built React app; it is the only container with a public port and it forwards `/api` and `/hubs` (SignalR WebSocket) to **api**. **api** is the ASP.NET Core backend, split into four Clean Architecture layers: Api, Application, Domain and Infrastructure. **prometheus** collects metrics from the API every 5 seconds, and **grafana** shows them on a dashboard.

Data is stored in Supabase (PostgreSQL), and push notifications go through the browser's push service (Apple or Google) using VAPID keys. To make the app reachable from a phone over HTTPS, I expose it with a Cloudflare Tunnel.

---
## Tech Stack

| Layer      | Technology                                                   |
|------------|--------------------------------------------------------------|
| Backend    | C#, ASP.NET Core (.NET 11), Clean Architecture, EF  Core     |
| Real-time  | SignalR (WebSockets)                                         |
| Database   | PostgreSQL on Supabase                                       |
| Frontend   | React, TypeScript, Vite                                      |
| Mobile     | Progressive Web App, service worker, Web Push (VAPID)        |
| Auth       | JWT, invite-code registration                                |
| DevOps     | Docker, Docker Compose, GitHub Actions (CI)                  |
| Monitoring | Prometheus, Grafana                                          |

---
## Project Structure

```
WeAleksa/
│
├── backend/
│   │
│   ├── Chat.Api/                  controllers, SignalR hub, middleware
│   │   ├── Controllers/
│   │   ├── Hubs/
│   │   └── Middleware/
│   │
│   ├── Chat.Application/          business logic, no framework code
│   │   ├── DTOs/                  Auth, Chat, Contact, Media, Message, Push
│   │   ├── Exceptions/
│   │   ├── Interfaces/            repository and service contracts
│   │   └── Services/
│   │
│   ├── Chat.Domain/               core model
│   │   ├── Entities/
│   │   └── Enums/
│   │
│   ├── Chat.Infrastructure/       implementations of the interfaces
│   │   ├── Data/                  EF Core DbContext
│   │   ├── Migrations/
│   │   ├── Repositories/
│   │   └── Services/              encryption, push, file storage, tokens
│   │
│   └── Dockerfile
│
├── frontend/                      React + TypeScript app (Vite), PWA
│   │
│   ├── src/
│   │   ├── api/                   calls to the backend (REST)
│   │   ├── components/            reusable UI pieces
│   │   ├── hooks/                 custom React hooks
│   │   ├── pages/                 screens such as the chat list and chats
│   │   ├── types/                 TypeScript types
│   │   ├── utils/                 helpers, such as push notification setup
│   │   └── sw.js                  service worker (push notifications)
│   │
│   ├── Dockerfile
│   └── nginx.conf
│
├── monitoring/                    Prometheus config
├── docs/                          architecture diagram
├── .github/workflows/             CI pipeline
├── docker-compose.yml
└── README.md
```


---
## Screenshots

### Login / Register

<p align="center">
  <img src="docs/login.png" alt="Login page" width="260">
  &nbsp;&nbsp;&nbsp;
  <img src="docs/register.png" alt="Register page" width="260">
</p>

<p align="center"><em>Sign in with your account, or register with an invite code.</em></p>

### Chathub

<p align="center">
  <img src="docs/chats.png" alt="Chat list" width="260">
</p>

<p align="center"><em>The chat list updates live over SignalR. Chats are sorted by the latest message, with a preview of the last message ([media] for photos and voice notes), the time, and a red badge with the number of unread messages. The bell in the top left turns push notifications on or off for this device, and the + button starts a new chat or group.</em></p>

### Private chat

<p align="center">
  <img src="docs/privchat.png" alt="Private chat" width="260">
</p>

<p align="center"><em>Private chat with text, photos and voice messages.</em></p>

### Contacts

<p align="center">
  <img src="docs/contacts.png" alt="Contacts" width="260">
</p>

<p align="center"><em>Add friends by username, start a chat or remove a contact.</em></p>

### Group chats

<p align="center">
  <img src="docs/group1.png" alt="Group chat 1" width="250">
  &nbsp;
  <img src="docs/group2.png" alt="Group chat 2" width="250">
  &nbsp;
  <img src="docs/group3.png" alt="Group chat 3" width="250">
</p>

<p align="center"><em>Create a group, chat with everyone in it, and as the owner add or remove members.</em></p>