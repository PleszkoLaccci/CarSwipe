import './Login.css'
import logo from '../assets/CarSwipeLogo.png'

export default function Register() {
  return (
    <>
    <header className="auth-header">
        <img src={logo} alt="CarSwipe"/>
    </header>

      <div className="auth-card">
        <h1>Regisztráció</h1>
        <p className="auth-subtitle">Hozz létre fiókot, és találd meg a következő autód.</p>

        <form>
          <label htmlFor="name"><b>Név</b></label>
          <input type="text" id="name" placeholder="Teljes név" required />

          <label htmlFor="email"><b>E-mail cím</b></label>
          <input type="email" id="email" placeholder="nev@email.hu" required />

          <label htmlFor="password"><b>Jelszó</b></label>
          <input type="password" id="password" placeholder="Legalább 8 karakter" minLength={8} required />

          <label htmlFor="password2"><b>Jelszó újra</b></label>
          <input type="password" id="password2" minLength={8} required />

          <button type="submit">Fiók létrehozása</button>
        </form>

        <p className="auth-foot">Van már fiókod? <a href="#bejelentkezes">Bejelentkezés</a></p>
      </div>
    </>
  )
}