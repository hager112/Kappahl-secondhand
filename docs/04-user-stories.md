# 04 – User stories

Utkast. Uppdateras efter kundens svar torsdag 3 dec.

Prioritet enligt MoSCoW: **Must** = byggs i Del B, **Should** = bör byggas, **Could** = om tid finns, **Won't** = inte i den här versionen.

## Epics
| Epic | Namn | Use case |
|---|---|---|
| E1 | Inloggning och behörighet | UC-1 |
| E2 | Registrera och sälja plagg | UC-2, UC-3 |
| E3 | Regler och uppföljning | UC-4, UC-5 |
| E4 | Användare och butiker | UC-6 |

## Översikt
| Id | Story | Roll | Prioritet | Use case |
|---|---|---|---|---|
| US-1.1 | Logga in | Alla | Must | UC-1 |
| US-1.2 | Logga ut | Alla | Must | UC-1 |
| US-2.1 | Registrera plagg | Butikspersonal | Must | UC-2 |
| US-2.2 | Få prisförslag | Butikspersonal | Must | UC-2 |
| US-2.3 | Se min butiks plagg | Butikspersonal | Must | UC-3 |
| US-2.4 | Markera plagg som sålt | Butikspersonal | Must | UC-3 |
| US-2.5 | Neka plagg med orsak | Butikspersonal | Should | UC-2 |
| US-2.6 | Ändra prisförslag med motivering | Butikspersonal | Should | UC-2 |
| US-2.7 | Registrera flera plagg i rad | Butikspersonal | Could | UC-2 |
| US-3.1 | Sätta prisregler | Samordnare | Must | UC-4 |
| US-3.2 | Se statistik per butik | Samordnare | Must | UC-5 |
| US-3.3 | Se historik över regeländringar | Samordnare | Could | UC-4 |
| US-3.4 | Exportera statistik till Excel | Samordnare | Won't | UC-5 |
| US-4.1 | Skapa användare | Admin | Must | UC-6 |
| US-4.2 | Stänga av konto | Admin | Should | UC-6 |
| US-4.3 | Skapa butik | Admin | Should | UC-6 |

---

## E1 – Inloggning och behörighet

### US-1.1 Logga in (Must)
**Som** anställd **vill jag** logga in med e-post och lösenord **så att** jag bara kommer åt det min roll får se.

**Use case:** UC-1

- [ ] **Givet** ett aktivt konto, **när** jag anger rätt e-post och lösenord, **så** loggas jag in och ser startsidan för min roll.
- [ ] **Givet** fel lösenord, **när** jag loggar in, **så** visas "Fel e-post eller lösenord" och jag loggas inte in.
- [ ] **Givet** ett avstängt konto, **när** jag loggar in, **så** nekas inloggningen.

### US-1.2 Logga ut (Must)
**Som** anställd **vill jag** logga ut **så att** ingen annan kan använda mitt konto i kassan.

**Use case:** UC-1

- [ ] **Givet** att jag är inloggad, **när** jag klickar på "Logga ut", **så** kommer jag till inloggningssidan.
- [ ] **Givet** att jag har loggat ut, **när** jag går tillbaka i webbläsaren, **så** måste jag logga in igen.

---

## E2 – Registrera och sälja plagg

### US-2.1 Registrera plagg (Must)
**Som** butikspersonal **vill jag** registrera ett inlämnat barnplagg **så att** det kan säljas i butiken.

**Use case:** UC-2

- [ ] **Givet** att jag är inloggad, **när** jag fyller i varumärke, kategori, storlek, säsong och skick och sparar, **så** sparas plagget med status "Till salu" i min butik och jag får en plaggkod.
- [ ] **Givet** att ett obligatoriskt fält saknas, **när** jag sparar, **så** sparas inget och jag ser vilket fält som saknas.

### US-2.2 Få prisförslag (Must)
**Som** butikspersonal **vill jag** få ett prisförslag automatiskt **så att** jag inte behöver gissa priset.

**Use case:** UC-2

- [ ] **Givet** en prisregel för "Ytterplagg, skick Bra", **när** jag väljer den kategorin och skicket, **så** visas regelns pris som förslag.
- [ ] **Givet** att ingen prisregel finns för kategorin, **när** jag väljer den, **så** visas "Ingen prisregel finns, kontakta samordnaren".

### US-2.3 Se min butiks plagg (Must)
**Som** butikspersonal **vill jag** se en lista över min butiks plagg **så att** jag vet vad som finns till salu.

**Use case:** UC-3

- [ ] **Givet** att jag tillhör butik A, **när** jag öppnar plagglistan, **så** ser jag bara plagg från butik A.
- [ ] **Givet** listan, **när** jag filtrerar på status, **så** visas bara plagg med den statusen.

### US-2.4 Markera plagg som sålt (Must)
**Som** butikspersonal **vill jag** markera ett plagg som sålt **så att** huvudkontoret ser vad som säljs.

**Use case:** UC-3

- [ ] **Givet** ett plagg "Till salu" i min butik, **när** jag markerar det som sålt, **så** får det status "Sålt" och dagens datum.
- [ ] **Givet** ett plagg som redan är sålt, **när** jag försöker ändra status, **så** nekas det.

### US-2.5 Neka plagg med orsak (Should)
**Som** butikspersonal **vill jag** registrera att ett plagg nekas, med orsak, **så att** huvudkontoret ser varför plagg inte tas emot.

**Use case:** UC-2

- [ ] **Givet** ett plagg som inte uppfyller kraven, **när** jag väljer "Neka" och en orsak, **så** sparas det med status "Nekat" och orsaken.
- [ ] **Givet** att ingen orsak är vald, **när** jag nekar, **så** sparas inget.

### US-2.6 Ändra prisförslag med motivering (Should)
**Som** butikspersonal **vill jag** kunna ändra prisförslaget med en motivering **så att** jag kan ta hänsyn till sådant regeln inte täcker.

**Use case:** UC-2

- [ ] **Givet** ett prisförslag, **när** jag ändrar priset och skriver en motivering, **så** sparas både föreslaget och ändrat pris.
- [ ] **Givet** att motivering saknas, **när** jag sparar ett ändrat pris, **så** sparas inget.

### US-2.7 Registrera flera plagg i rad (Could)
**Som** butikspersonal **vill jag** spara och direkt registrera nästa plagg **så att** det går snabbt när en kund lämnar in en hel påse.

**Use case:** UC-2

- [ ] **Givet** att jag har sparat ett plagg, **när** jag väljer "Spara och registrera nästa", **så** öppnas ett tomt formulär direkt.

---

## E3 – Regler och uppföljning

### US-3.1 Sätta prisregler (Must)
**Som** samordnare **vill jag** sätta pris per kategori och skicknivå **så att** alla butiker prissätter lika.

**Use case:** UC-4

- [ ] **Givet** att jag är samordnare, **när** jag sparar ett pris för en kategori och ett skick, **så** används det i nya prisförslag i alla butiker.
- [ ] **Givet** ett negativt eller tomt pris, **när** jag sparar, **så** sparas inget och jag får ett felmeddelande.

### US-3.2 Se statistik per butik (Must)
**Som** samordnare **vill jag** se antal inlämnade, andel sålda och tid till försäljning per butik **så att** jag vet vilka butiker som behöver stöd.

**Use case:** UC-5

- [ ] **Givet** registrerade plagg i flera butiker, **när** jag öppnar "Översikt", **så** ser jag siffrorna per butik.
- [ ] **Givet** en butik utan plagg, **när** jag öppnar översikten, **så** visas "Inga plagg registrerade" för den butiken.

### US-3.3 Se historik över regeländringar (Could)
**Som** samordnare **vill jag** se vem som ändrade en prisregel och när **så att** jag kan följa upp ändringar.

**Use case:** UC-4

- [ ] **Givet** att en regel har ändrats, **när** jag öppnar regeln, **så** ser jag vem som ändrade den och när.

### US-3.4 Exportera statistik till Excel (Won't)
**Som** samordnare **vill jag** exportera statistik till Excel **så att** jag kan använda den i rapporter.

**Use case:** UC-5

*Ingår inte i den här versionen.*

---

## E4 – Användare och butiker

### US-4.1 Skapa användare (Must)
**Som** admin **vill jag** skapa konton med roll och butik **så att** varje anställd får rätt behörighet.

**Use case:** UC-6

- [ ] **Givet** att jag är admin, **när** jag anger namn, e-post, roll och butik, **så** skapas kontot.
- [ ] **Givet** en e-post som redan finns, **när** jag skapar kontot, **så** skapas inget nytt konto.
- [ ] **Givet** rollen butikspersonal utan butik, **när** jag sparar, **så** sparas inget.

### US-4.2 Stänga av konto (Should)
**Som** admin **vill jag** stänga av kontot för en anställd som har slutat **så att** personen inte kan logga in längre.

**Use case:** UC-6

- [ ] **Givet** ett aktivt konto, **när** jag stänger av det, **så** kan personen inte logga in.

### US-4.3 Skapa butik (Should)
**Som** admin **vill jag** lägga till en ny butik **så att** personal där kan kopplas till den.

**Use case:** UC-6

- [ ] **Givet** att jag är admin, **när** jag anger butikens namn och ort, **så** skapas butiken och kan väljas för nya användare.

---

## Missbruksberättelser

### MB-1 Se en annan butiks plagg
**Som** butikspersonal i butik A **försöker jag** öppna ett plagg från butik B genom att ändra id:t i adressen eller API-anropet.

- [ ] **Givet** att jag tillhör butik A, **när** jag hämtar ett plagg från butik B, **så** svarar systemet **404 Not Found**, så att det inte avslöjas att plagget finns.

### MB-2 Ändra prisregler utan att vara samordnare
**Som** butikspersonal **försöker jag** ändra en prisregel direkt via API:t.

- [ ] **Givet** att jag är inloggad som butikspersonal, **när** jag skickar en ändring till prisreglerna, **så** svarar systemet **403 Forbidden** och regeln är oförändrad.

### MB-3 Använda API:t utan att vara inloggad
**Som** någon utan konto **försöker jag** hämta plagglistan direkt från API:t.

- [ ] **Givet** att ingen token skickas, **när** jag anropar API:t, **så** svarar systemet **401 Unauthorized**.

### MB-4 Ändra priset på ett sålt plagg
**Som** butikspersonal **försöker jag** ändra priset på ett plagg som redan är sålt.

- [ ] **Givet** ett plagg med status "Sålt", **när** jag skickar ett nytt pris, **så** nekas ändringen och priset är oförändrat.

### MB-5 Skapa konton utan att vara admin
**Som** samordnare **försöker jag** skapa ett nytt användarkonto via API:t.

- [ ] **Givet** att jag är inloggad som samordnare, **när** jag skickar en förfrågan om att skapa en användare, **så** svarar systemet **403 Forbidden** och inget konto skapas.
