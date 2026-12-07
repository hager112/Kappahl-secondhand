# 04 – User stories

Uppdaterad efter kundens svar, se [02-kundfragor](02-kundfragor.md).

Prioritet enligt MoSCoW: **Must** = byggs i Del B, **Should** = bör byggas, **Could** = om tid finns, **Won't** = inte i den här versionen.

## Epics
| Epic | Namn | Use case |
|---|---|---|
| E1 | Inloggning och behörighet | UC-1 |
| E2 | Registrera och sälja plagg | UC-2, UC-3 |
| E3 | Regler och uppföljning | UC-4, UC-5 |
| E4 | Användare och butiker | UC-6 |

## Översikt
| Id | Story | Roll | Prioritet | Use case | Kundsvar |
|---|---|---|---|---|---|
| US-1.1 | Logga in | Alla | Must | UC-1 | 1 |
| US-1.2 | Logga ut | Alla | Must | UC-1 | – |
| US-2.1 | Registrera plagg | Butikspersonal | Must | UC-2 | 3, 4 |
| US-2.2 | Få prisförslag | Butikspersonal | Must | UC-2 | 5 |
| US-2.3 | Se min butiks plagg | Butikspersonal | Must | UC-3 | 1, 10 |
| US-2.4 | Markera plagg som sålt | Butikspersonal | Must | UC-3 | 8 |
| US-2.5 | Neka plagg | Butikspersonal | Won't | UC-2 | 7 |
| US-2.6 | Justera pris ±20 % med motivering | Butikspersonal | Must | UC-2 | 5 |
| US-2.7 | Registrera flera plagg på samma inlämning | Butikspersonal | Must | UC-2 | 2 |
| US-2.8 | Sök plagg | Butikspersonal | Should | UC-3 | 3 |
| US-2.9 | Se plagg äldre än 60 dagar | Butikspersonal | Should | UC-3 | 7 |
| US-2.10 | Ändringshistorik per plagg | Butikspersonal | Should | UC-3 | 8 |
| US-2.11 | Bild på plagg | Butikspersonal | Could | UC-2 | 4 |
| US-2.12 | Streckkod på prislapp | Butikspersonal | Won't | UC-2 | 3 |
| US-3.1 | Sätta grundpris per kategori | Samordnare | Must | UC-4 | 5, 6 |
| US-3.2 | Översikt per butik | Samordnare | Must | UC-5 | 9, 10 |
| US-3.3 | Historik över prisändringar | Samordnare | Could | UC-4 | 8 |
| US-3.4 | Exportera statistik till Excel | Samordnare | Won't | UC-5 | – |
| US-4.1 | Skapa användare | Admin | Must | UC-6 | 1 |
| US-4.2 | Inaktivera konto | Admin | Must | UC-6 | 1 |
| US-4.3 | Skapa butik | Admin | Should | UC-6 | 1 |

## Fasta regler från kunden
- **Varumärke:** bara Kappahl eller Newbie.
- **Skick:** A (som nytt), B (lite använt), C (synligt använt). Sämre än C tas inte emot och registreras inte.
- **Prisförslag:** grundpris för kategorin × skickfaktor. A = 1,0, B = 0,7, C = 0,4.
- **Prisjustering:** högst ±20 % från förslaget, och motivering krävs.
- **Ändrad prisregel:** gäller bara nya plagg.
- **Osålt efter 60 dagar:** skickas till återvinning.

---

## E1 – Inloggning och behörighet

### US-1.1 Logga in (Must)
**Som** anställd **vill jag** logga in med e-post och lösenord **så att** jag bara kommer åt det min roll får se.

**Use case:** UC-1

- [ ] **Givet** ett aktivt konto, **när** jag anger rätt e-post och lösenord, **så** loggas jag in och ser startsidan för min roll.
- [ ] **Givet** fel lösenord, **när** jag loggar in, **så** visas "Fel e-post eller lösenord" och jag loggas inte in.
- [ ] **Givet** ett inaktiverat konto, **när** jag loggar in, **så** nekas inloggningen.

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

- [ ] **Givet** att jag är inloggad, **när** jag väljer varumärke, kategori, storlek och skick och sparar, **så** sparas plagget med status "Till salu" i min butik.
- [ ] **Givet** att plagget har sparats, **när** registreringen är klar, **så** visas ett plaggnummer som jag kan skriva på prislappen.
- [ ] **Givet** att ett obligatoriskt fält saknas, **när** jag sparar, **så** sparas inget och jag ser vilket fält som saknas.
- [ ] **Givet** ett annat varumärke än Kappahl eller Newbie, **när** jag sparar, **så** nekas det.

### US-2.2 Få prisförslag (Must)
**Som** butikspersonal **vill jag** få ett prisförslag automatiskt **så att** jag inte behöver gissa priset.

**Use case:** UC-2

- [ ] **Givet** att grundpriset för Ytterplagg är 100 kr, **när** jag väljer Ytterplagg och skick B, **så** visas förslaget 70 kr.
- [ ] **Givet** samma kategori, **när** jag väljer skick A eller C, **så** visas 100 kr respektive 40 kr.

### US-2.3 Se min butiks plagg (Must)
**Som** butikspersonal **vill jag** se en lista över min butiks plagg **så att** jag vet vad som finns till salu.

**Use case:** UC-3

- [ ] **Givet** att jag tillhör butik A, **när** jag öppnar plagglistan, **så** ser jag bara plagg från butik A.
- [ ] **Givet** listan, **när** jag filtrerar på status, **så** visas bara plagg med den statusen.

### US-2.4 Markera plagg som sålt (Must)
**Som** butikspersonal **vill jag** markera ett plagg som sålt **så att** huvudkontoret ser vad som säljs.

**Use case:** UC-3

- [ ] **Givet** ett plagg "Till salu" i min butik, **när** jag markerar det som sålt, **så** får det status "Sålt" och dagens datum.
- [ ] **Givet** ett plagg som redan är sålt, **när** jag försöker ändra pris eller status, **så** nekas det.

### US-2.5 Neka plagg (Won't)
*Kunden svarade att plagg som inte godtas lämnas tillbaka direkt och inte registreras. Ingår inte.*

### US-2.6 Justera pris med motivering (Must)
**Som** butikspersonal **vill jag** kunna justera prisförslaget med en motivering **så att** jag kan ta hänsyn till sådant regeln inte täcker.

**Use case:** UC-2

- [ ] **Givet** prisförslaget 70 kr, **när** jag sätter 80 kr och skriver en motivering, **så** sparas både förslaget och det nya priset.
- [ ] **Givet** prisförslaget 70 kr, **när** jag sätter 90 kr (mer än +20 %), **så** sparas inget och jag ser "Priset får avvika högst 20 %".
- [ ] **Givet** ett ändrat pris utan motivering, **när** jag sparar, **så** sparas inget.

### US-2.7 Registrera flera plagg på samma inlämning (Must)
**Som** butikspersonal **vill jag** registrera alla plagg från en påse på samma inlämning **så att** det går snabbt när det är kö.

**Use case:** UC-2

- [ ] **Givet** en påbörjad inlämning, **när** jag väljer "Spara och registrera nästa", **så** öppnas ett tomt formulär kopplat till samma inlämning.
- [ ] **Givet** en inlämning med tre plagg, **när** jag avslutar, **så** ser jag en lista med alla tre plaggnummer.

### US-2.8 Sök plagg (Should)
**Som** butikspersonal **vill jag** söka på plaggnummer, märke, storlek och kategori **så att** jag hittar plagget även om prislappen har försvunnit.

**Use case:** UC-3

- [ ] **Givet** plagg i min butik, **när** jag söker på Newbie, storlek 86 och Overall, **så** visas bara matchande plagg från min butik.

### US-2.9 Se plagg äldre än 60 dagar (Should)
**Som** butikspersonal **vill jag** se vilka plagg som inte sålts på 60 dagar **så att** de kan skickas till återvinning.

**Use case:** UC-3

- [ ] **Givet** ett plagg som registrerades för 61 dagar sedan och inte är sålt, **när** jag öppnar listan, **så** markeras det "Till återvinning".

### US-2.10 Ändringshistorik per plagg (Should)
**Som** butikspersonal **vill jag** se vem som ändrade ett plagg och när **så att** ändringar går att följa upp.

**Use case:** UC-3

- [ ] **Givet** att ett pris eller en status har ändrats, **när** jag öppnar plagget, **så** ser jag vem som ändrade, vad och när.

### US-2.11 Bild på plagg (Could)
**Som** butikspersonal **vill jag** ladda upp en bild **så att** plagget blir lättare att känna igen.

**Use case:** UC-2

- [ ] **Givet** ett registrerat plagg, **när** jag laddar upp en bild, **så** visas den i plagglistan.

### US-2.12 Streckkod på prislapp (Won't)
*Kunden kallar det "bra att ha". Ingår inte i den här versionen.*

---

## E3 – Regler och uppföljning

### US-3.1 Sätta grundpris per kategori (Must)
**Som** samordnare **vill jag** sätta grundpriset per kategori **så att** alla butiker prissätter lika.

**Use case:** UC-4

- [ ] **Givet** att jag är samordnare, **när** jag ändrar grundpriset för Ytterplagg till 120 kr, **så** används det i nya prisförslag i alla butiker.
- [ ] **Givet** ett plagg som redan är prissatt, **när** grundpriset ändras, **så** behåller plagget sitt gamla pris.
- [ ] **Givet** ett negativt eller tomt pris, **när** jag sparar, **så** sparas inget och jag får ett felmeddelande.

### US-3.2 Översikt per butik (Must)
**Som** samordnare **vill jag** se antal inlämnade plagg, andel sålda och genomsnittlig tid på hängaren per butik **så att** jag ser vilka butiker som når målet.

**Use case:** UC-5

- [ ] **Givet** registrerade plagg i flera butiker, **när** jag öppnar "Översikt", **så** ser jag de tre siffrorna per butik.
- [ ] **Givet** en butik där färre än 50 % sålts inom 30 dagar, **när** jag öppnar översikten, **så** markeras butiken som under målet.
- [ ] **Givet** en butik utan plagg, **när** jag öppnar översikten, **så** visas "Inga plagg registrerade".

### US-3.3 Historik över prisändringar (Could)
**Som** samordnare **vill jag** se vem som ändrade ett grundpris och när **så att** jag kan följa upp ändringar.

**Use case:** UC-4

- [ ] **Givet** att ett grundpris har ändrats, **när** jag öppnar kategorin, **så** ser jag vem som ändrade och när.

### US-3.4 Exportera statistik till Excel (Won't)
*Ingår inte i den här versionen.*

---

## E4 – Användare och butiker

### US-4.1 Skapa användare (Must)
**Som** admin **vill jag** skapa konton med roll och butik **så att** varje anställd får rätt behörighet.

**Use case:** UC-6

- [ ] **Givet** att jag är admin, **när** jag anger namn, e-post, roll och butik, **så** skapas kontot.
- [ ] **Givet** en e-post som redan finns, **när** jag skapar kontot, **så** skapas inget nytt konto.
- [ ] **Givet** rollen butikspersonal utan butik, **när** jag sparar, **så** sparas inget.

### US-4.2 Inaktivera konto (Must)
**Som** admin **vill jag** inaktivera kontot för en anställd som har slutat **så att** personen inte kan logga in längre.

**Use case:** UC-6

- [ ] **Givet** ett aktivt konto, **när** jag inaktiverar det, **så** kan personen inte logga in.
- [ ] **Givet** att kontot är inaktiverat, **när** butikens plagglista öppnas, **så** ligger plaggen som personen registrerat kvar i butiken.

### US-4.3 Skapa butik (Should)
**Som** admin **vill jag** lägga till en ny butik **så att** personal där kan kopplas till den.

**Use case:** UC-6

- [ ] **Givet** att jag är admin, **när** jag anger butikens namn och ort, **så** skapas butiken och kan väljas för nya användare.

---

## Missbruksberättelser

### MB-1 Se en annan butiks plagg
**Som** butikspersonal i butik A **försöker jag** öppna ett plagg från butik B genom att ändra id:t i adressen eller API-anropet.

- [ ] **Givet** att jag tillhör butik A, **när** jag hämtar ett plagg från butik B, **så** svarar systemet **404 Not Found**, så att det inte avslöjas att plagget finns.

### MB-2 Ändra grundpris utan att vara samordnare
**Som** butikspersonal **försöker jag** ändra ett grundpris direkt via API:t.

- [ ] **Givet** att jag är inloggad som butikspersonal, **när** jag skickar en ändring av grundpriset, **så** svarar systemet **403 Forbidden** och priset är oförändrat.

### MB-3 Använda API:t utan att vara inloggad
**Som** någon utan konto **försöker jag** hämta plagglistan direkt från API:t.

- [ ] **Givet** att ingen token skickas, **när** jag anropar API:t, **så** svarar systemet **401 Unauthorized**.

### MB-4 Ändra priset på ett sålt plagg
**Som** butikspersonal **försöker jag** ändra priset på ett plagg som redan är sålt.

- [ ] **Givet** ett plagg med status "Sålt", **när** jag skickar ett nytt pris, **så** nekas ändringen och priset är oförändrat.

### MB-5 Skapa konton utan att vara admin
**Som** samordnare **försöker jag** skapa ett nytt användarkonto via API:t.

- [ ] **Givet** att jag är inloggad som samordnare, **när** jag skickar en förfrågan om att skapa en användare, **så** svarar systemet **403 Forbidden** och inget konto skapas.

### MB-6 Sätta ett för lågt pris
**Som** butikspersonal **försöker jag** sätta priset 50 % under förslaget genom att skicka det direkt till API:t.

- [ ] **Givet** prisförslaget 100 kr, **när** jag skickar priset 50 kr, **så** svarar systemet **400 Bad Request** och plagget sparas inte.
