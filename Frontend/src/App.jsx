import { useEffect, useState } from 'react'
import Login from './pages/Login.jsx'
import Register from './pages/Register.jsx'
import Swipe from './pages/Swipe.jsx'
import Detail from './pages/Detail.jsx'
import Favourite from './pages/Favourite.jsx'
import Message from './pages/Message.jsx'
import MyCar from './pages/MyCar.jsx'
import Navbar from './components/Navbar.jsx'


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

  if (page == '#swipe') {
    return (
      <>
        <Navbar />
        <Swipe />
      </>
    )
  }

  if (page == '#kedvencek') {
    return (
      <>
        <Navbar />
        <Favourite />
      </>
    )
  }

  if (page == '#uzenetek') {
    return (
      <>
        <Navbar />
        <Message />
      </>
    )
  }

  if (page == '#autoim') {
    return (
      <>
        <Navbar />
        <MyCar />
      </>
    )
  }

  if (page.startsWith('#auto/')) {
    const carId = page.split('/')[1]
    return (
      <>
        <Navbar />
        <Detail carId={carId} />
      </>
    )
  }

  return <Login />
}
