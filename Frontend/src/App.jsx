import { useEffect, useState } from 'react'
import Login from './pages/Login.jsx'
import Register from './pages/Register.jsx'

export default function App() {
  const [page, setPage] = useState(window.location.hash)

  useEffect(() => {
    const change = () => setPage(window.location.hash)
    window.addEventListener('hashchange', change)
    return () => window.removeEventListener('hashchange', change)
  }, [])

  if (page == '#regisztracio') {
    return <Register />
  }

  return <Login />
}