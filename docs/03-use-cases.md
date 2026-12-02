# 03 – Use cases

Use cases bygger på personas i [01-foretaget](01-foretaget.md). De uppdateras efter kundens svar torsdag 3 dec.

## Use case-diagram

```mermaid
flowchart LR
    BP["👤 Butikspersonal<br/>(Amira)"]
    SA["👤 Samordnare<br/>(Kim)"]
    AD["👤 Admin<br/>(Ahmed)"]

    subgraph System["Second hand-verktyget"]
        UC1(["UC-1 Logga in"])
        UC2(["UC-2 Registrera inlämnat plagg"])
        UC3(["UC-3 Uppdatera plaggets status"])
        UC4(["UC-4 Sätta regler för skick och pris"])
        UC5(["UC-5 Följa statistik per butik"])
        UC6(["UC-6 Hantera användare och butiker"])
    end

    BP --- UC1
    BP --- UC2
    BP --- UC3
    SA --- UC1
    SA --- UC4
    SA --- UC5
    AD --- UC1
    AD --- UC6
```

---

## UC-1 Logga in

**Aktör:** Butikspersonal, Samordnare, Admin

**Förvillkor:** Användaren har ett aktivt konto som admin har skapat.

**Huvudflöde:**
1. Användaren öppnar verktyget och anger e-post och lösenord.
2. Systemet kontrollerar uppgifterna.
3. Systemet loggar in användaren och visar startsidan för hens roll.

**Alternativa flöden:**
- 3a. Butikspersonal ser sin egen butiks plagglista. Samordnare ser översikten för alla butiker. Admin ser användare och butiker.

**Felflöden:**
- 2a. Fel e-post eller lösenord: systemet visar "Fel e-post eller lösenord" utan att avslöja vilket som var fel.
- 2b. Kontot är avstängt: inloggningen nekas.

---

## UC-2 Registrera inlämnat plagg

**Aktör:** Butikspersonal

**Förvillkor:** Användaren är inloggad och kopplad till en butik. Det finns aktiva regler för skick och pris.

**Huvudflöde:**
1. Användaren väljer "Nytt plagg".
2. Användaren anger varumärke, kategori, storlek och säsong.
3. Användaren väljer skicknivå.
4. Systemet visar ett prisförslag utifrån samordnarens regler.
5. Användaren godkänner priset.
6. Systemet sparar plagget med status "Till salu", kopplat till användarens butik, och visar en plaggkod.

**Alternativa flöden:**
- 2a. Kunden lämnar in flera plagg. Användaren väljer "Spara och registrera nästa".
- 5a. Användaren ändrar priset och skriver en motivering. Systemet sparar både föreslaget och ändrat pris.

**Felflöden:**
- 2b. Plagget uppfyller inte kraven (fel varumärke, trasigt, fel säsong): användaren väljer "Neka" och anger orsak. Plagget sparas som "Nekat".
- 2c. Ett obligatoriskt fält saknas: systemet sparar inte och visar vilket fält som saknas.
- 4a. Det finns ingen prisregel för kategorin: systemet visar "Ingen prisregel finns, kontakta samordnaren" och sparar inte.

---

## UC-3 Uppdatera plaggets status

**Aktör:** Butikspersonal

**Förvillkor:** Användaren är inloggad. Plagget finns i användarens egen butik.

**Huvudflöde:**
1. Användaren söker fram plagget med plaggkoden.
2. Systemet visar plaggets uppgifter och status.
3. Användaren väljer "Markera som sålt".
4. Systemet sparar status "Sålt" och datumet.

**Alternativa flöden:**
- 3a. Plagget har inte sålts inom den tid samordnaren har bestämt. Användaren markerar det som "Ej sålt".

**Felflöden:**
- 1a. Plaggkoden finns inte: systemet visar "Plagget hittades inte".
- 1b. Plagget tillhör en annan butik: systemet visar samma meddelande, "Plagget hittades inte", så att andra butikers plagg inte avslöjas.
- 3b. Plagget är redan sålt: statusen kan inte ändras igen.

---

## UC-4 Sätta regler för skick och pris

**Aktör:** Samordnare

**Förvillkor:** Användaren är inloggad som samordnare.

**Huvudflöde:**
1. Samordnaren öppnar "Regler".
2. Systemet visar skicknivåer och prisregler per kategori.
3. Samordnaren ändrar till exempel priset för "Ytterplagg, skick Bra".
4. Systemet sparar regeln och vem som ändrade den, och när.
5. Nya prisförslag i alla butiker följer den nya regeln.

**Alternativa flöden:**
- 3a. Samordnaren lägger till en ny kategori med pris för varje skicknivå.

**Felflöden:**
- 3b. Priset är negativt eller tomt: systemet sparar inte och visar felmeddelande.
- 5a. Plagg som redan har prissatts behåller sitt gamla pris. *(Antagande, bekräftas av kunden.)*

---

## UC-5 Följa statistik per butik

**Aktör:** Samordnare

**Förvillkor:** Användaren är inloggad som samordnare. Det finns registrerade plagg.

**Huvudflöde:**
1. Samordnaren öppnar "Översikt".
2. Systemet visar per butik: antal inlämnade plagg, andel sålda och genomsnittlig tid till försäljning.
3. Samordnaren väljer en butik för att se detaljer.

**Alternativa flöden:**
- 2a. Samordnaren filtrerar på period, till exempel senaste 30 dagarna.

**Felflöden:**
- 2b. En butik saknar plagg för perioden: systemet visar "Inga plagg registrerade" i stället för ett fel.

---

## UC-6 Hantera användare och butiker

**Aktör:** Admin

**Förvillkor:** Användaren är inloggad som admin.

**Huvudflöde:**
1. Admin öppnar "Användare".
2. Admin väljer "Ny användare" och anger namn, e-post, roll och butik.
3. Systemet skapar kontot.

**Alternativa flöden:**
- 2a. Admin skapar en ny butik först, och kopplar sedan användaren till den.
- 2b. Admin byter butik för en anställd som flyttar.
- 2c. Admin stänger av kontot för en anställd som har slutat. Personen kan inte logga in längre.

**Felflöden:**
- 2d. E-postadressen finns redan: systemet skapar inget nytt konto.
- 2e. Butikspersonal saknar butik: systemet kräver att en butik väljs.

---

## Koppling till user stories
Varje use case delas upp i user stories i [04-user-stories](04-user-stories.md).
