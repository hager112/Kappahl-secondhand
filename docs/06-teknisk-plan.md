# 06 – Teknisk plan

Utkast. Uppdateras efter kundens svar torsdag 3 dec.

## Domänmodell (ER-diagram)

```mermaid
erDiagram
    STORE ||--o{ USER : "har personal"
    STORE ||--o{ GARMENT : "tar emot"
    USER ||--o{ GARMENT : "registrerar"
    CATEGORY ||--o{ GARMENT : "tillhör"
    CATEGORY ||--o{ PRICE_RULE : "har"
    USER ||--o{ PRICE_RULE : "ändrade senast"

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
    }
    PRICE_RULE {
        int Id PK
        int CategoryId FK
        string Condition "Nyskick, Bra, Okej"
        decimal Price
        int UpdatedByUserId FK
        datetime UpdatedAt
    }
    GARMENT {
        int Id PK
        string Code "plaggkod"
        int StoreId FK
        int RegisteredByUserId FK
        int CategoryId FK
        string Brand
        string Size
        string Season
        string Condition
        decimal SuggestedPrice
        decimal Price
        string PriceComment "krävs om Price skiljer sig"
        string Status "TillSalu, Salt, EjSalt, Nekat"
        string RejectReason
        datetime RegisteredAt
        datetime SoldAt
    }
```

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

- **Frontend:** React. Visar olika vyer beroende på roll.
- **API:** .NET 10 Web API med lager: Controllers → Services → EF Core. DTO:er in och ut, validering och felhantering.
- **Databas:** EF Core med migreringar och påhittad testdata.
- **Inloggning:** hashade lösenord och JWT med roll och butiks-id.
- **Drift:** Docker och publik adress, driftsatt från GitHub Actions.

## API-endpoints

| Metod | Endpoint | Roll | Beskrivning | Story |
|---|---|---|---|---|
| POST | /api/auth/login | Alla | Logga in, få JWT | US-1.1 |
| GET | /api/garments | Butikspersonal | Lista den egna butikens plagg, filter på status | US-2.3 |
| GET | /api/garments/{id} | Butikspersonal | Hämta ett plagg i egen butik | US-2.4 |
| POST | /api/garments | Butikspersonal | Registrera plagg | US-2.1 |
| GET | /api/garments/price-suggestion | Butikspersonal | Hämta prisförslag för kategori och skick | US-2.2 |
| PATCH | /api/garments/{id}/status | Butikspersonal | Markera som sålt eller ej sålt | US-2.4 |
| POST | /api/garments/reject | Butikspersonal | Registrera nekat plagg med orsak | US-2.5 |
| GET | /api/price-rules | Samordnare | Lista prisregler | US-3.1 |
| PUT | /api/price-rules/{id} | Samordnare | Ändra prisregel | US-3.1 |
| GET | /api/stats/stores | Samordnare | Statistik per butik | US-3.2 |
| GET | /api/users | Admin | Lista användare | US-4.1 |
| POST | /api/users | Admin | Skapa användare | US-4.1 |
| PATCH | /api/users/{id}/deactivate | Admin | Stänga av konto | US-4.2 |
| POST | /api/stores | Admin | Skapa butik | US-4.3 |

## Behörighetsmatris

### Vad varje roll får göra

| Åtgärd | Butikspersonal | Samordnare | Admin |
|---|---|---|---|
| Logga in | ✅ | ✅ | ✅ |
| Registrera plagg | ✅ egen butik | ❌ 403 | ❌ 403 |
| Se plagg | ✅ egen butik | ✅ alla (via statistik) | ❌ 403 |
| Ändra status på plagg | ✅ egen butik | ❌ 403 | ❌ 403 |
| Se och ändra prisregler | ❌ 403 | ✅ | ❌ 403 |
| Se statistik per butik | ❌ 403 | ✅ | ❌ 403 |
| Skapa och stänga av användare | ❌ 403 | ❌ 403 | ✅ |
| Skapa butik | ❌ 403 | ❌ 403 | ✅ |

### Vilken data varje roll ser

| Roll | Ser |
|---|---|
| Butikspersonal | Bara plagg där `StoreId` = egen butik. Plagg i andra butiker ger **404**. |
| Samordnare | Prisregler och sammanställd statistik för alla butiker. |
| Admin | Användare och butiker. Inte plagg eller priser. |
| Ej inloggad | Ingenting. Alla anrop utom login ger **401**. |

## Mätvärden

1. **Andel sålda plagg per butik inom 30 dagar.** Visar om gemensamma prisregler gör att plaggen säljs. Mäts från `RegisteredAt` och `SoldAt`.
2. **Tid att registrera ett plagg.** Målet är under en minut (Amiras behov). Mäts som tiden från att formuläret öppnas tills plagget sparas.

*För VG mäts båda på riktigt i Del B och resultatet redovisas i README.*
