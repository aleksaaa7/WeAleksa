import { NavLink, useNavigate } from 'react-router-dom'
import { clearTokens } from '../api/tokenStorage'

function NavBar() {
  const navigate = useNavigate()

  function handleLogout() {
    clearTokens()
    navigate('/login')
  }

  return (
    <nav className="tabbar">
      <NavLink to="/" end>
        Chats
      </NavLink>
      <NavLink to="/contacts">Contacts</NavLink>
      <button onClick={handleLogout}>Log out</button>
    </nav>
  )
}

export default NavBar