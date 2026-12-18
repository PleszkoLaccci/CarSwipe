import '../css/Login.css'
import logo from '../assets/CarSwipeLogo.png'
import { useState } from 'react'
import { API_URL } from '../api.js'

export default function Register() {

  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [password2, setPassword2] = useState('')
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  async function handleSubmit(e) {
    e.preventDefault()
    setError('')
    setSuccess('')

    if(password !== password2){
      setError('A jelszavak nem egyeznek.')
      return
    }
    try{
      const response = await fetch(`${API_URL}/Auth/Register`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({ name, email, password })
      })
      const data = await response.json()

      if(!response.ok){
        setError(data.message || "Hibás adatok")
        return
      }

      setSuccess("Sikeres regisztráció")
      setTimeout(() => {
        (window.location.hash = '#bejelentkezes')
      }, 500);
    }
    catch(err){
      setError("Nem sikerült regisztrálni")
    }
  }

  return (
    <>
    <header className="auth-header">
        <img src={logo} alt="CarSwipe"/>
    </header>

      <div className="auth-card">
        <h1>Regisztráció</h1>
        <p className="auth-subtitle">Hozz létre fiókot, és találd meg a következő autód.</p>

        <form onSubmit={handleSubmit}>
          <label htmlFor="name"><b>Név</b></label>
          <input type="text" id="name" placeholder="Teljes név" required value={name} onChange={(e) => setName(e.target.value)}/>

          <label htmlFor="email"><b>E-mail cím</b></label>
          <input type="email" id="email" placeholder="nev@email.hu" required value={email} onChange={(e) => setEmail(e.target.value)}/>

          <label htmlFor="password"><b>Jelszó</b></label>
          <input type="password" id="password" placeholder="Legalább 8 karakter" minLength={8} required value={password} onChange={(e) => setPassword(e.target.value)}/>

          <label htmlFor="password2"><b>Jelszó újra</b></label>
          <input type="password" id="password2" minLength={8} required value={password2} onChange={(e) => setPassword2(e.target.value)}/>

          {error && <p style={{ color: 'red' }}>{error}</p>}
          {success && <p style={{ color: 'green' }}>{success}</p>}

          <button type="submit">Fiók létrehozása</button>
        </form>

        <p className="auth-foot">Van már fiókod? <a href="#bejelentkezes">Bejelentkezés</a></p>
      </div>
    </>
  )
}