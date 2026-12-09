# 03 – Use cases

Use cases bygger på personas i [01-foretaget](01-foretaget.md) och kundens svar i [02-kundfragor](02-kundfragor.md).

## Use case-diagram

```mermaid
flowchart LR
    BP["👤 Butikspersonal<br/>(Amira)"]
    SA["👤 Samordnare<br/>(Kim)"]
    AD["👤 Admin<br/>(Ahmed)"]

    subgraph System["Second hand-verktyget"]
        UC1(["UC-1 Logga in"])
        UC2(["UC-2 Registrera inlämning"])
        UC3(["UC-3 Hantera butikens plagg"])
        UC4(["UC-4 Sätta grundpris per kategori"])
        UC5(["UC-5 Följa översikt per butik"])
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
- 2b. Kontot är inaktiverat: inloggningen nekas.

---

## UC-2 Registrera inlämning

**Aktör:** Butikspersonal

**Förvillkor:** Användaren är inloggad och kopplad till en butik. Alla kategorier har ett grundpris.

**Huvudflöde:**
1. En kund lämnar in en påse med barnkläder. Användaren väljer "Ny inlämning".
2. Användaren väljer varumärke (Kappahl eller Newbie), kategori, storlek och skick (A, B eller C).
3. Systemet visar ett prisförslag: grundpris för kategorin × skickfaktor (A 1,0, B 0,7, C 0,4).
4. Användaren godkänner priset och väljer "Spara och registrera nästa".
5. Systemet sparar plagget med status "Till salu", kopplat till inlämningen och butiken, och visar plaggnumret.
6. Steg 2–5 upprepas för varje plagg i påsen.
7. Användaren avslutar inlämningen och ser en lista med alla plaggnummer att skriva på prislapparna.

**Alternativa flöden:**
- 4a. Användaren justerar priset med högst ±20 % och skriver en motivering. Systemet sparar både förslaget och det nya priset.

**Felflöden:**
- 2a. Plagget är sämre än skick C eller av ett annat varumärke: plagget tas inte emot och registreras inte. Personalen lämnar tillbaka det till kunden eller till textilinsamlingen.
- 2b. Ett obligatoriskt fält saknas: systemet sparar inte och visar vilket fält som saknas.
- 4b. Priset avviker mer än 20 % från förslaget: systemet sparar inte och visar "Priset får avvika högst 20 %".
- 4c. Priset är ändrat men motivering saknas: systemet sparar inte.

---

## UC-3 Hantera butikens plagg

**Aktör:** Butikspersonal

**Förvillkor:** Användaren är inloggad. Plaggen finns i användarens egen butik.

**Huvudflöde:**
1. Användaren öppnar plagglistan och ser butikens plagg.
2. Användaren söker fram ett plagg med plaggnumret.
3. Systemet visar plaggets uppgifter, status och ändringshistorik.
4. Användaren väljer "Markera som sålt".
5. Systemet sparar status "Sålt", datumet och vem som gjorde ändringen.

**Alternativa flöden:**
- 2a. Prislappen har försvunnit. Användaren söker på märke, storlek och kategori i stället.
- 1a. Plagg som inte har sålts på 60 dagar visas som "Till återvinning".

**Felflöden:**
- 2b. Plaggnumret finns inte: systemet visar "Plagget hittades inte".
- 2c. Plagget tillhör en annan butik: systemet visar samma meddelande, "Plagget hittades inte", så att andra butikers plagg inte avslöjas.
- 4a. Plagget är redan sålt: pris och status kan inte ändras.

---

## UC-4 Sätta grundpris per kategori

**Aktör:** Samordnare

**Förvillkor:** Användaren är inloggad som samordnare.

**Huvudflöde:**
1. Samordnaren öppnar "Grundpriser".
2. Systemet visar alla kategorier med grundpris och vad A, B och C blir i kronor.
3. Samordnaren ändrar grundpriset för till exempel Ytterplagg.
4. Systemet sparar priset och vem som ändrade det, och när.
5. Nya prisförslag i alla butiker använder det nya grundpriset.

**Alternativa flöden:**
- 3a. Samordnaren lägger till en ny kategori med grundpris.

**Felflöden:**
- 3b. Priset är negativt eller tomt: systemet sparar inte och visar ett felmeddelande.
- 5a. Plagg som redan har prissatts behåller sitt gamla pris.

---

## UC-5 Följa översikt per butik

**Aktör:** Samordnare

**Förvillkor:** Användaren är inloggad som samordnare.

**Huvudflöde:**
1. Samordnaren öppnar "Översikt".
2. Systemet visar per butik: antal inlämnade plagg, andel sålda och genomsnittlig tid på hängaren.
3. Systemet markerar butiker där färre än 50 % av plaggen sålts inom 30 dagar.
4. Samordnaren ser bara sammanställda siffror per butik, aldrig enskilda plagg (minsta möjliga behörighet).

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
- 2b. En anställd har slutat. Admin inaktiverar kontot. Personen kan inte logga in längre, men plaggen hen registrerat ligger kvar i butiken.

**Felflöden:**
- 2c. E-postadressen finns redan: systemet skapar inget nytt konto.
- 2d. Butikspersonal saknar butik: systemet kräver att en butik väljs.

---

## Koppling till user stories
Varje use case delas upp i user stories i [04-user-stories](04-user-stories.md).
