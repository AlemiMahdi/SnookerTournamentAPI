## Manuell testning i Swagger (före åtgärd) – 2026-12-27 / 2026-12-29

| # | Krav | Anrop | Förväntat | Faktiskt | Resultat |
|---|------|-------|-----------|----------|----------|
| 1 | KRAV-02 | GET /api/players | 200 + lista | 200 + lista | OK |
| 2 | KRAV-02 | GET /api/players/999 | 404 | 404 | OK |
| 3 | –       | POST /api/players med eget id (t.ex. 10) | 400 | 500 (IDENTITY_INSERT) | FEL |
| 4 | KRAV-01 | POST /api/players, id 0, email ronnie@example.com | 409 | 201, spelare id 10 skapad | FEL |
| 5 | KRAV-03 | POST /api/tournaments/1/registrations, body 1 | 200 | 200 "Spelaren har anmälts." | OK |
| 6 | KRAV-04 | Samma anrop igen (2 gånger) | 409 "Spelaren är redan anmäld." | 200 "Spelaren har anmälts." | FEL |
| 7 | KRAV-03 | POST /api/tournaments/1/registrations, body 999 | 404 "Spelaren finns inte." | 404 "Spelaren finns inte." | OK |
| 8 | KRAV-06 | GET /api/tournaments/1/players | 200, Ronnie en gång | 200, Ronnie tre gånger | FEL (följd av KRAV-04) |
| 9 | KRAV-06 | GET /api/tournaments/999/players | 404 | 200 + tom lista [] | AVVIKELSE |
| 10 | KRAV-07 | POST /api/tournaments/1/draw (1 unik spelare) | 400, lottning nekas | 500 NotImplementedException | FEL |

### Observationer
- **#3:** API:t kraschar när klienten skickar med ett eget Id i stället för att svara med ett valideringsfel.
- **#8:** Deltagarlistan visar korrekt det som finns i databasen. Dubbletterna beror på att KRAV-04 saknas.
- **#9:** Inget krav specificerar beteendet, men `200 []` går inte att skilja från en turnering som finns men saknar spelare.
- **#10:** `CreateDraw` kastar `NotImplementedException`. Lottningen är inte implementerad.

### Miljö
Windows, .NET 8, SQL Server (localhost), Visual Studio, Swagger via https://localhost:7146, webbläsare Brave.