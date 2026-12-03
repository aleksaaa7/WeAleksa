import { Route, Routes } from 'react-router-dom'
import ProtectedRoute from './components/ProtectedRoute'
import ChatPage from './pages/ChatPage'
import ChatsPage from './pages/ChatsPage'
import ContactsPage from './pages/ContactsPage'
import LoginPage from './pages/LoginPage'
import MembersPage from './pages/MembersPage'
import NewGroupPage from './pages/NewGroupPage'
import RegisterPage from './pages/RegisterPage'

function App() {
  return (
    <div className="app">
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route
          path="/"
          element={
            <ProtectedRoute>
              <ChatsPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/contacts"
          element={
            <ProtectedRoute>
              <ContactsPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/chat/:id"
          element={
            <ProtectedRoute>
              <ChatPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/chat/:id/members"
          element={
            <ProtectedRoute>
              <MembersPage />
            </ProtectedRoute>
          }
        />
        <Route
          path="/group/new"
          element={
            <ProtectedRoute>
              <NewGroupPage />
            </ProtectedRoute>
          }
        />
      </Routes>
    </div>
  )
}

export default App