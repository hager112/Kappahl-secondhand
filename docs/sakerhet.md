# Säkerhet

Här beskrivs hur appen skyddar inloggning, data och behörigheter, och hur varje missbruksberättelse (MB) hanteras i koden. Alla skydd finns i backend, eftersom frontend går att kringgå.

## Inloggning

- Lösenord sparas aldrig i klartext. De hashas med BCrypt (`BCrypt.Net-Next`) när kontot skapas.
- Inloggning ger en JWT som gäller i 60 minuter. Den innehåller användarens id, namn, e-post, roll och butik.
- Den hemliga JWT-nyckeln finns inte i koden. Lokalt ligger den i user-secrets och på Render i miljövariabeln `Jwt__Key`.
- Fel e-post, fel lösenord och inaktiverat konto ger samma svar (401 "Fel e-post eller lösenord"), så att ingen kan ta reda på vilka konton som finns.
- Efter fem misslyckade försök spärras inloggningen i 15 minuter (429), via `LoginAttemptService`.
- Frontend sparar token i `sessionStorage`, som töms när fliken stängs. "Logga ut" tar bort den direkt.

## Behörigheter

Varje controller har `[Authorize(Roles = ...)]`, och butik hämtas alltid från token, aldrig från det som skickas in.

| Roll | Får | Får inte |
|---|---|---|
| Butikspersonal | Registrera, söka och sälja plagg i sin egen butik | Se andra butiker, ändra grundpriser, hantera konton |
| Samordnare | Se sammanställda siffror per butik, ändra grundpriser | Se enskilda plagg, registrera plagg, hantera konton |
| Admin | Skapa och inaktivera konton, skapa butiker | Registrera plagg, ändra grundpriser |
| Ej inloggad | Logga in | Allt annat (401) |

## Missbruksberättelser

| MB | Hot | Skydd i koden | Test |
|---|---|---|---|
| MB-1 | Personal ser eller ändrar en annan butiks plagg | Alla frågor filtrerar på `StoreId` från token. Fel butik ger 404, så att det inte avslöjas att plagget finns. | `Butikspersonal_ser_inte_annan_butiks_plagg`, `Personal_i_annan_butik_kan_inte_lagga_plagg_i_inlamningen` |
| MB-2 | Någon annan än samordnaren ändrar grundpriser | `PUT /api/categories/{id}` kräver rollen Samordnare. Vem som ändrade och när sparas. | `Butikspersonal_kan_inte_andra_grundpris` |
| MB-3 | Anrop utan inloggning | Alla endpoints utom inloggning kräver giltig token (401). | `MB3_anrop_utan_token_ger_401`, `Utan_token_ger_401` |
| MB-4 | Ett plagg markeras som sålt i fel butik eller två gånger | Butiken kontrolleras (404), och ett sålt plagg kan inte säljas igen (409). Varje försäljning loggas i `ChangeLog`. | `Personal_i_annan_butik_kan_inte_markera_plagg_som_salt`, `Samma_plagg_kan_inte_saljas_tva_ganger` |
| MB-5 | Någon skapar konton eller ger sig själv högre roll | `/api/users` och `/api/stores` kräver rollen Admin. Admin kan inte inaktivera sitt eget konto. | `Butikspersonal_kan_inte_skapa_konton`, `Admin_kan_inte_inaktivera_sig_sjalv` |
| MB-6 | Personal sätter orimliga priser | Pris får avvika högst 20 % från förslaget och kräver då motivering. Både förslag och valt pris sparas. | `Pris_mer_an_20_procent_over_forslaget_ger_400`, `Justerat_pris_utan_motivering_ger_400` |

## Indata

- Alla DTO:er har valideringsattribut (`[Required]`, `[Range]`, `[StringLength]`, `[EmailAddress]`). Felaktig indata ger 400 med ProblemDetails.
- EF Core använder parametrar i alla frågor, vilket skyddar mot SQL-injektion.
- React escapar all text automatiskt, vilket skyddar mot XSS.

## Kända begränsningar

- Databasen är SQLite och ligger i containern på Render. Den återställs till testdata när tjänsten startar om. I en riktig drift skulle den bytas mot en hanterad databas, till exempel PostgreSQL.
- Spärren efter fem försök sparas i minnet och nollställs vid omstart.
- Gratisplanen på Render somnar efter en stund utan trafik, så första anropet kan ta upp till en minut. 