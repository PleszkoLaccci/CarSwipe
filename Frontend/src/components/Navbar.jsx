export default function Navbar() {

  function logout() {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    sessionStorage.removeItem('token')
    sessionStorage.removeItem('user')
    window.location.hash = '#bejelentkezes'
  }

  return (
    <nav>
      <a href="#swipe">Swipe</a>
      <a href="#kedvencek">Kedvencek</a>
      <a href="#uzenetek">Üzenetek</a>
      <a href="#autoim">Autóim</a>
      <button onClick={logout}>Kijelentkezés</button>
    </nav>
  )
}
