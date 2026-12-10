import './Login.css'
import logo from '../assets/CarSwipeLogo.png'

export default function Login() {
  return (
    <>
    <header className="auth-header">
        <img src={logo} alt="CarSwipe"/>
    </header>
    
      <div className="auth-card">
        <h1>Bejelentkezés</h1>
        <p className="auth-subtitle">Üdv újra! Folytasd a swipe-olást.</p>

        <form>
          <label htmlFor="email"><b>E-mail cím</b></label>
          <input type="email" id="email"/>

          <label htmlFor="password"><b>Jelszó</b></label>
          <input type="password" id="password" />

          <label className="auth-check">
            <input type="checkbox" /> Maradjak bejelentkezve
          </label>

          <button type="submit">Bejelentkezés</button>
        </form>

        <p className="auth-foot">Nincs még fiókod? <a href="#regisztracio">Regisztráció</a></p>
      </div>
    </>
  )
}