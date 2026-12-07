# 06 – Teknisk plan

Uppdaterad efter kundens svar, se [02-kundfragor](02-kundfragor.md).

## Domänmodell (ER-diagram)

```mermaid
erDiagram
    STORE ||--o{ USER : "har personal"
    STORE ||--o{ SUBMISSION : "tar emot"
    STORE ||--o{ GARMENT : "säljer"
    USER ||--o{ SUBMISSION : "registrerar"
    SUBMISSION ||--|{ GARMENT : "innehåller"
    CATEGORY ||--o{ GARMENT : "tillhör"
    GARMENT ||--o{ CHANGE_LOG : "har historik"
    USER ||--o{ CHANGE_LOG : "gjorde ändring"

    STORE {
        int Id PK
        string Name
        string City
    }
    USER {
        int Id PK
        string Name
        string Email
        string PasswordHash
        string Role "Butikspersonal, Samordnare, Admin"
        int StoreId FK "null för samordnare och admin"
        bool IsActive
    }
    CATEGORY {
        int Id PK
        string Name "t.ex. Ytterplagg, Byxor"
        decimal BasePrice "grundpris"
        int UpdatedByUserId FK
        datetime UpdatedAt
    }
    SUBMISSION {
        int Id PK
        int StoreId FK
        int RegisteredByUserId FK
        datetime CreatedAt
    }
    GARMENT {
        int Id PK
        string Number "plaggnummer"
        int SubmissionId FK
        int StoreId FK
        int CategoryId FK
        string Brand "Kappahl, Newbie"
        string Size
        string Condition "A, B, C"
        decimal SuggestedPrice "sparas vid registrering"
        decimal Price
        string PriceComment "krävs om Price skiljer sig"
        string Status "TillSalu, Salt, TillAtervinning"
        datetime RegisteredAt
        datetime SoldAt
    }
    CHANGE_LOG {
        int Id PK
        int GarmentId FK
        int UserId FK
        string Field "t.ex. Price, Status"
        string OldValue
        string NewValue
        datetime ChangedAt
    }
```

## Affärsregler

| Regel | Var den ligger |
|---|---|
| Prisförslag = `Category.BasePrice × skickfaktor` (A 1,0 · B 0,7 · C 0,4) | `PriceService` |
| Pris får avvika högst ±20 % från förslaget, motivering krävs | Validering i `GarmentService` |
| `SuggestedPrice` sparas på plagget, så att ändrat grundpris bara gäller nya plagg | `GarmentService` |
| Sålt plagg kan inte ändras | `GarmentService` |
| Osålt efter 60 dagar visas som "Till återvinning" | Fråga i `GarmentService` |
| Varje ändring av pris eller status loggas | `CHANGE_LOG` |
| Varumärke bara Kappahl eller Newbie | Enum + validering |

## Arkitektur

```mermaid
flowchart LR
    U["👤 Webbläsare"] --> FE["React-frontend"]
    FE -- "HTTPS + JWT" --> C
    subgraph API["ASP.NET Core Web API (.NET 10)"]
        C["Controllers"] --> S["Services (affärsregler)"]
        S --> R["EF Core DbContext"]
    end
    R --> DB[("Databas")]
```

- **Frontend:** React. Visar olika vyer beroende på roll, med laddnings- och feltillstånd.
- **API:** .NET 10 Web API med lager: Controllers → Services → EF Core. DTO:er in och ut, validering och felhantering.
- **Databas:** EF Core med migreringar och påhittad testdata.
- **Inloggning:** hashade lösenord och JWT med roll och butiks-id.
- **Drift:** Docker och publik adress, driftsatt från GitHub Actions.

## API-endpoints

| Metod | Endpoint | Roll | Beskrivning | Story |
|---|---|---|---|---|
| POST | /api/auth/login | Alla | Logga in, få JWT | US-1.1 |
| POST | /api/submissions | Butikspersonal | Starta en inlämning | US-2.7 |
| POST | /api/submissions/{id}/garments | Butikspersonal | Registrera plagg på inlämningen | US-2.1, US-2.6 |
| GET | /api/price-suggestion?categoryId=&condition= | Butikspersonal | Hämta prisförslag | US-2.2 |
| GET | /api/garments | Butikspersonal | Lista egen butiks plagg, filter på status och sök | US-2.3, US-2.8, US-2.9 |
| GET | /api/garments/{id} | Butikspersonal | Hämta ett plagg i egen butik, med historik | US-2.10 |
| PATCH | /api/garments/{id}/sold | Butikspersonal | Markera som sålt | US-2.4 |
| GET | /api/categories | Samordnare | Lista kategorier och grundpriser | US-3.1 |
| PUT | /api/categories/{id} | Samordnare | Ändra grundpris | US-3.1 |
| GET | /api/stats/stores | Samordnare | Översikt per butik | US-3.2 |
| GET | /api/users | Admin | Lista användare | US-4.1 |
| POST | /api/users | Admin | Skapa användare | US-4.1 |
| PATCH | /api/users/{id}/deactivate | Admin | Inaktivera konto | US-4.2 |
| POST | /api/stores | Admin | Skapa butik | US-4.3 |

## Behörighetsmatris

### Vad varje roll får göra

| Åtgärd | Butikspersonal | Samordnare | Admin |
|---|---|---|---|
| Logga in | ✅ | ✅ | ✅ |
| Registrera plagg | ✅ egen butik | ❌ 403 | ❌ 403 |
| Se och söka plagg | ✅ egen butik | ❌ 403 | ❌ 403 |
| Markera plagg som sålt | ✅ egen butik | ❌ 403 | ❌ 403 |
| Se och ändra grundpriser | ❌ 403 | ✅ | ❌ 403 |
| Se översikt per butik | ❌ 403 | ✅ alla butiker | ❌ 403 |
| Skapa och inaktivera användare | ❌ 403 | ❌ 403 | ✅ |
| Skapa butik | ❌ 403 | ❌ 403 | ✅ |

### Vilken data varje roll ser

| Roll | Ser |
|---|---|
| Butikspersonal | Bara plagg där `StoreId` = egen butik. Plagg i andra butiker ger **404**. |
| Samordnare | Grundpriser och sammanställd statistik för alla butiker. |
| Admin | Användare och butiker. Inte plagg eller priser. |
| Ej inloggad | Ingenting. Alla anrop utom login ger **401**. |

## Mätvärden

1. **Andel sålda plagg inom 30 dagar, per butik.** Kundens mål är minst 50 %. Mäts från `RegisteredAt` och `SoldAt`.
2. **Tid att registrera ett plagg.** Kundens krav är under en minut per plagg. Mäts från att formuläret öppnas tills plagget sparas.
