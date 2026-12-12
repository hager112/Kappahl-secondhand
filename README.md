# Kappahl Second Hand – Inlämningsuppgift 1

Verktyg för inlämning, gradering och prissättning av second hand-barnkläder i butik. Fiktivt case inspirerat av Kappahl, med påhittad data.

## Länkar
- **Publicerad app:** https://kappahl-secondhand.onrender.com
- **Klickbar prototyp:** https://claude.ai/artifact/NxF2GdSUaUwdcXQ52KWqpT
- **GitHub Project:** https://github.com/users/hager112/projects/4
- **Demovideo:** bifogad i inlämningen på Learnpoint

> Appen körs på Renders gratisplan. Den somnar efter en stund utan trafik, så första sidladdningen kan ta upp till en minut. Databasen återställs till testdata när tjänsten startar om.

## Testkonton
Alla konton har lösenordet `Test123!`

| Roll | E-post | Butik | Vad man kan testa |
|---|---|---|---|
| Butikspersonal | amira@test.se | Nordstan | Ny inlämning, prisförslag, butikens plagg, markera sålt, historik |
| Butikspersonal | lina@test.se | Frölunda | Ser bara Frölundas plagg, inte Nordstans |
| Samordnare | kim@test.se | – | Översikt per butik och grundpriser |
| Admin | ahmed@test.se | – | Skapa och inaktivera användare, skapa butiker |
| Inaktiverad | elin@test.se | Mölndal | Kan inte logga in |

## Roller
- **Butikspersonal:** registrerar inlämnade plagg och ser bara sin egen butiks plagg
- **Samordnare:** sätter grundpriser och följer statistik för alla butiker
- **Admin:** hanterar butiker och användare

## Teknik
- **Backend:** .NET 10 Web API, EF Core 10 och SQLite, JWT-inloggning, BCrypt för lösenord
- **Frontend:** React med Vite och React Router
- **Tester:** xUnit och WebApplicationFactory (60 integrations- och enhetstester)
- **CI:** GitHub Actions bygger och testar backend och frontend vid varje pull request
- **CD:** Render bygger Dockerfilen och publicerar automatiskt vid varje merge till main

## Köra lokalt

Krav: .NET 10 SDK och Node 22 eller senare.

**1. Sätt den hemliga JWT-nyckeln (en gång)**
```
dotnet user-secrets set "Jwt:Key" "en-lang-hemlig-nyckel-pa-minst-32-tecken" --project src/Kappahl.Api
```

**2. Starta API:t** (http://localhost:5028)
```
cd src/Kappahl.Api
dotnet run
```
Databasen skapas och fylls med testdata automatiskt.

**3. Starta frontend i en ny terminal** (http://localhost:5173)
```
cd src/Kappahl.Web
npm install
npm run dev
```

**4. Kör testerna**
```
dotnet test
```

## Projektstruktur
| Mapp | Innehåll |
|---|---|
| `src/Kappahl.Api` | Controllers, Services, Dtos, Models, Data och Migrations |
| `src/Kappahl.Web` | React-appen (`src/pages` innehåller vyerna) |
| `tests/Kappahl.Tests` | Alla tester |
| `.github/workflows` | CI-flödet |
| `Dockerfile` | Bygger React och API:t till en container för Render |
| `docs` | All dokumentation |

## Del A – Förstå kunden
| Del | Innehåll |
|---|---|
| [01 – Företaget](docs/01-foretaget.md) | Kappahl, intressenter, personas, problemet och scope |
| [02 – Kundfrågor](docs/02-kundfragor.md) | Frågor, kundens svar och vad varje svar ändrade |
| [03 – Use cases](docs/03-use-cases.md) | Use case-diagram och sex use cases |
| [04 – User stories](docs/04-user-stories.md) | 21 user stories med MoSCoW och sex missbruksberättelser |
| [05 – Design](docs/05-design/README.md) | Wireframes, skisser, story → vy och designbeslut |
| [06 – Teknisk plan](docs/06-teknisk-plan.md) | ER-diagram, arkitektur, API, behörighetsmatris och mätvärden |
| [Board](docs/board/) | Skärmdumpar av vyerna i GitHub Project |

## Del B – Bygga och leverera
| Del | Innehåll |
|---|---|
| [Säkerhet](docs/sakerhet.md) | Inloggning, behörigheter och hur varje missbruksberättelse skyddas och testas |
| [Reflektion](docs/reflektion.md) | Vad som gick bra, vad som var svårt och vad jag skulle göra annorlunda |
| [AI-logg](docs/ai-logg.md) | Hur AI användes och vad jag själv gjorde |

## Notering
GitHub-fältet för typ heter **Item type**, eftersom namnet "Type" är reserverat i GitHub.
