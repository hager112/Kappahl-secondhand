# 02 – Kundfrågor

Frågorna ställdes på Learnpoint 30 nov. Kunden (Kim, samordnare cirkulära affärer) svarade 7 dec.

## Sammanfattning: det viktigaste som ändrades

| Före svaren | Efter svaren |
|---|---|
| Skick: Nyskick / Bra / Okej | Skick: **A, B, C**. Sämre än C tas inte emot |
| Pris per kategori och skick | **Grundpris per kategori × faktor** (A 1,0 · B 0,7 · C 0,4) |
| Säsong var ett fält | **Säsong tas bort** i första versionen |
| Alla märken | **Bara Kappahl och Newbie** |
| Ett plagg i taget | **En inlämning med flera plagg** |
| Fri prisändring med motivering | Prisändring **max ±20 %**, motivering krävs |
| Ingen tidsgräns | Osålt efter **60 dagar** → återvinning |
| Ingen sökfunktion | **Sök på plaggnummer, märke, storlek och kategori** |

---

## Frågor, svar och vad det ändrade

### 1. Roller
**Fråga:** Vad ska butikspersonal, samordnare och admin kunna göra? Ska personalen bara se sin egen butiks plagg? Vad händer med kontot och plaggen när en anställd slutar?

**Svar:** Butikspersonal registrerar och ser sin butiks plagg. Samordnaren ser alla butiker och sätter prisreglerna. Admin hanterar butiker och användare. När någon slutar inaktiverar admin kontot. Plaggen ligger kvar i butiken.

**Det här ändrade:** Bekräftar behörighetsmatrisen. Konton inaktiveras i stället för att raderas (`IsActive`), och plagg är kopplade till **butiken**, inte till personen. US-4.2 *Inaktivera konto* blir Must.

### 2. Inlämning i butik
**Fråga:** Lämnar kunder in ett plagg eller en påse? Hur lång tid får registreringen ta?

**Svar:** Oftast en påse med flera plagg. Under en minut per plagg, och flera plagg ska kunna registreras på samma inlämning.

**Det här ändrade:** Ny entitet **Inlämning** som samlar flera plagg. US-2.7 *Registrera flera plagg i rad* går från Could till **Must**. Mätvärde 2 (under en minut per plagg) bekräftas.

### 3. Koppling mellan plagg och system
**Fråga:** Streckkod eller QR-kod? Vad händer om etiketten försvinner?

**Svar:** Varje plagg får ett nummer som appen visar, och personalen skriver det på prislappen. Streckkod är "bra att ha". Försvinner lappen söker man på märke, storlek och kategori.

**Det här ändrade:** Plaggnummer skapas automatiskt och visas efter registrering. Ny story **US-2.8 Sök plagg** (Should). Streckkod blir Won't i den här versionen.

### 4. Information och skick
**Fråga:** Vilken information måste registreras? Fasta skicknivåer eller checklista?

**Svar:** Varumärke (bara Kappahl eller Newbie), kategori, storlek och skick. Skick A (som nytt), B (lite använt), C (synligt använt). Sämre än C tas inte emot. Bild är "bra att ha".

**Det här ändrade:** Varumärke blir en lista med två val. Skicknivåerna blir A, B och C. Bild blir Could. Fältet säsong tas bort.

### 5. Prisförslag
**Fråga:** Vad bygger priset på? Säsong? Får butiken ändra priset?

**Svar:** Grundpris per kategori × faktor för skicket: A 1,0, B 0,7, C 0,4. Säsong påverkar inte i första versionen. Butiken får justera ±20 %, och då måste de skriva varför.

**Det här ändrade:** Prisformeln blir `Grundpris × Skickfaktor`. Prisändring valideras: max ±20 % och motivering krävs. US-2.6 går från Should till **Must**. Ny missbruksberättelse **MB-6**: försöka sätta priset 50 % lägre.

### 6. Ändrade prisregler
**Fråga:** Gäller ändrade regler redan prissatta plagg? Olika regler per butik eller land?

**Svar:** Nej, en ändrad regel gäller bara nya plagg. Samma regler i alla butiker i första versionen.

**Det här ändrade:** Priset **sparas på plagget** när det registreras, så att gamla plagg inte påverkas. Antagandet i UC-4 bekräftades. Inga regler per butik.

### 7. Ej godtagna och osålda plagg
**Fråga:** Vad händer med plagg som inte godtas, och med plagg som inte säljs?

**Svar:** Plagg som inte godtas lämnas tillbaka till kunden eller till textilinsamlingen. Plagg som inte sålts på 60 dagar skickas till återvinning.

**Det här ändrade:** Nekade plagg registreras inte, så US-2.5 *Neka plagg* blir Won't. Ny status **Till återvinning** och ny story **US-2.9 Se plagg äldre än 60 dagar** (Should).

### 8. Får aldrig hända
**Fråga:** Vad får absolut inte hända? Ska systemet spara vem som ändrade vad och när?

**Svar:** Att någon ser eller ändrar en annan butiks plagg, och att priset på ett sålt plagg ändras. Ja, spara vem som ändrade vad och när.

**Det här ändrade:** Bekräftar MB-1 och MB-4. Ny entitet **Ändringslogg** och ny story **US-2.10 Ändringshistorik** (Should).

### 9. Siffror och mål
**Fråga:** Vilka siffror är viktigast? Finns ett mål?

**Svar:** Antal inlämnade plagg, andel sålda och genomsnittlig tid på hängaren, per butik. Målet är att hälften säljs inom 30 dagar.

**Det här ändrade:** US-3.2 *Statistik per butik* får exakt dessa tre siffror. Mätvärde 1 får ett mål: **minst 50 % sålda inom 30 dagar**.

### 10. Prioritet
**Fråga:** Vilka tre saker är viktigast i första versionen? Vad ska inte vara med?

**Svar:** Registrera med skick och prisförslag, se butikens plagg, och samordnarens översikt. Inte med: webbshop, kassakoppling och betalningar.

**Det här ändrade:** Must-stories fokuseras på just dessa tre områden. Webbshop, kassakoppling och betalningar står som Won't i scope.
