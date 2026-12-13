# CarSwipe

Használtautó-kereső „Tinder-stílusban”: a felhasználók autókat böngésznek és swipe-olnak, a hirdetők feltölthetik a saját autóikat.

![CarSwipe kódgráf](Dokumentáció/CarSwipeGraph.png)
*A projekt felépítése a [graphify](https://github.com/safishamsi/graphify) kódgráfján.*

## Technológiák

- **Frontend:** React 19 + Vite
- **Backend:** ASP.NET Core (.NET 10) Web API, Entity Framework Core, JWT-alapú bejelentkezés, BCrypt jelszó-hash
- **Adatbázis:** MySQL / MariaDB

## Mappaszerkezet

| Mappa | Tartalom |
|---|---|
| `Frontend/` | React alkalmazás (bejelentkezés, regisztráció, autók) |
| `Backend/` | ASP.NET Core API (`CarSwipe.API`) |
| `DB/` | Adatbázis-export (`carswipe.sql`) |
| `Dokumentáció/` | Dokumentáció és prezentáció |
| `autokepek/` | Autóképek |

## Indítás

### 1. Adatbázis
Indítsd el a MySQL-t (pl. XAMPP), majd importáld a `DB/carswipe.sql` fájlt phpMyAdminban.
Ez létrehozza a `carswipe` adatbázist.

### 2. Backend
```bash
cd Backend/CarSwipe.API/CarSwipe.API
dotnet run
```
Az API a `http://localhost:5067` címen fut, a dokumentációja itt érhető el: `http://localhost:5067/scalar/v1`.

### 3. Frontend
```bash
cd Frontend
npm install
npm run dev
```
Az oldal: `http://localhost:5173`

## API végpontok

| Metódus | Végpont | Leírás |
|---|---|---|
| POST | `/api/Auth/Register` | Regisztráció |
| POST | `/api/Auth/Login` | Bejelentkezés (JWT tokent ad vissza) |
| POST | `/api/Cars/AddCar` | Autó feltöltése |
| GET | `/api/Cars/MyOwnCars` | Saját autók |
| GET | `/api/Cars/CarsFeed` | Autók a swipe-oláshoz |

## Készítette

Pleszkó László, Kakszi Zalán, Engi Milán