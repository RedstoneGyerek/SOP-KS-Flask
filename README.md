# Egyetemi eseményszolgáltatás

REST API Flask és MySQL/MariaDB alapokon. Az API OpenAPI 3.0 specifikációja a
`/openapi.yaml` címen, interaktív dokumentációja pedig a `/docs` címen érhető el.

## Indítás Windows alatt

1. Hozz létre és aktiválj virtuális környezetet, majd telepítsd a függőségeket:

   ```powershell
   py -3.12 -m venv .venv
   .\.venv\Scripts\Activate.ps1
   python -m pip install -r requirements.txt
   ```

2. Indítsd el az XAMPP MariaDB/MyAQL adatbázisát:

   1. XAMPP parancssorral
      ```powershell
      if (-not (Test-Path .env)) { Copy-Item .env.example .env }
      .\start-xampp-mysql.ps1
      ```

      A szkript az XAMPP `D:\xampp\mysql_start.bat` fájlját indítja el. A megnyíló MySQL-konzolablakot hagyd nyitva. Az XAMPP MySQL modulja MariaDB-t futtat amit a projekt a MySQL protokollon keresztül használ. Ezen felül, ha a `.env` még nem létezik, a `.env.example` példa másolásával létrehozza.

   2. Ha a XAMPP control panelt használod, a MySQL Start gombjával tudod elindítani az adatbázist.

   A phpMyAdminban (`http://localhost/phpmyadmin`) hozd létre az `events`
   adatbázist `utf8mb4` karakterkészlettel, vagy futtasd az SQL fület megnyitva:

   ```sql
   CREATE DATABASE events CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   ```

   Az `API_TOKEN` értékét cseréld hosszú, véletlenszerű titokra.

3. Hozd létre az adatbázistáblákat és töltsd be a két alapértelmezett szervezőt:

   ```powershell
   flask --app run init-db
   ```

4. Indítsd el az API-t:

   ```powershell
   python run.py
   ```

   A szolgáltatás a `http://localhost:3000` címen figyel. PostgreSQL és
   MySQL/MariaDB támogatott; a kód SQLite-adatbázisra való konfigurálást elutasítja.

## Végpontok

| Metódus | Útvonal | Leírás |
| --- | --- | --- |
| `GET` | `/auth` | Bearer-token ellenőrzése |
| `GET` | `/events` | Minden esemény, dátum és kezdési idő szerint rendezve |
| `GET` | `/events?date=2026-10-15` | Események szűrése napra |
| `POST` | `/events` | Esemény létrehozása |
| `GET` | `/events/{event_id}` | Egy esemény lekérdezése |
| `PUT` | `/events/{event_id}` | Esemény teljes cseréje |
| `PATCH` | `/events/{event_id}` | Esemény részleges módosítása |
| `DELETE` | `/events/{event_id}` | Esemény törlése |
| `GET` | `/organizers` | Minden szervező |
| `GET` | `/organizers/{organizer_code}/events` | Szervező eseményei |
| `GET` | `/organizers/{organizer_code}/events?date=2026-10-15` | Szervező eseményei adott napon |

A `POST`, `PUT`, `PATCH` és `DELETE` kérésekhez szerveroldali Bearer-token szükséges:

```http
Authorization: Bearer <API_TOKEN>
Content-Type: application/json
```

Példa esemény:

```json
{
  "organizer_code": "ORG001",
  "title": "Nyílt nap",
  "event_date": "2026-10-15",
  "start_time": "09:00",
  "end_time": "12:00",
  "event_type": "egyetemi",
  "description": "Tájékoztató az érdeklődőknek"
}
```

## Megkötések
Az esemény időpontjának szabályosnak kell lennie, a kezdési időnek meg kell előznie a befejezési időt.
Az esemény szervezőjének azonosítója csak létező szervezőre mutathat (foreign key (alien kulcs)).
A szervezők létrehozása és módosítása a feladatban nem része az API-nak; helyi fejlesztéshez az adatbázis inicializálása (`init-db`) két példaszervezőt ad hozzá. Az inicializálás biztonságosan újrafuttatható, a létező szervezőket nem duplikálja.

## Tesztek

```powershell
python -m pytest
```
