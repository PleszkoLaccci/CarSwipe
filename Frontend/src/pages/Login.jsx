import '../css/Login.css'
import logo from '../assets/CarSwipeLogo.png'
import { useState } from 'react'
import { API_URL } from '../api.js'

export default function Login() {

  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [remember, setRemember] = useState(false)
  const [error, setError] = useState('')

  async function handleSubmit(e) {
    e.preventDefault()
    setError("")

    try {
      const response = await fetch(`${API_URL}/Auth/Login`,{
        method: "POST",
        headers: {'Content-Type': 'application/json'
        },
        body: JSON.stringify({ email, password })
      })

      const data = response.json()

      if(!response.ok){
        setError("Hivás email vagy jelszó")
        return
      }

      const storage = remember ? localStorage : sessionStorage
      storage.setItem('token', data.token)
      storage.setItem('user', JSON.stringify({userId : data.userId, name: data.name, email: data.email}))
      alert("Helo", data.name)
      window.location.hash = '#swipe'
      
    } catch (err) {
      setError("Nem sikerült bejelentkezni")
    }
  }



  return (
    <>
    <header className="auth-header">
        <img src={logo} alt="CarSwipe"/>
    </header>
    
      <div className="auth-card">
        <h1>Bejelentkezés</h1>
        <p className="auth-subtitle">Üdv újra! Folytasd a swipe-olást.</p>

        <form onSubmit={handleSubmit}>
          <label htmlFor="email"><b>E-mail cím</b></label>
          <input type="email" id="email" value={email} onChange={(e) => setEmail(e.target.value)}/>

          <label htmlFor="password"><b>Jelszó</b></label>
          <input type="password" id="password" value={password} onChange={(e) => setPassword(e.target.value)}/>

          <label className="auth-check">
            <input type="checkbox" value={remember} onChange={(e) => setRemember(e.target.value)}/> Maradjak bejelentkezve
          </label>

          <button type="submit">Bejelentkezés</button>
        </form>

        <p className="auth-foot">Nincs még fiókod? <a href="#regisztracio">Regisztráció</a></p>
      </div>
    </>
  )
}