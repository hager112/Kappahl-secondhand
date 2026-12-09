# 05 – Design

## Klickbar prototyp
**Länk:** https://claude.ai/artifact/NxF2GdSUaUwdcXQ52KWqpT

Logga in genom att välja ett testkonto. Huvudflödet för varje roll går att klicka igenom:

| Roll | Huvudflöde i prototypen |
|---|---|
| Butikspersonal (Amira) | Ny inlämning → märke, kategori, storlek, skick → prisförslag → spara och registrera nästa → plaggnummer → butikens plagg → sök → markera sålt |
| Samordnare (Kim) | Översikt per butik (mål 50 % inom 30 dagar) → grundpriser → ändra och spara |
| Admin (Ahmed) | Användare → skapa konto → inaktivera konto → butiker → skapa butik |

## Wireframes
| Vy | Bild | Use case |
|---|---|---|
| 1. Inloggning | ![Inloggning](Skärmbild%202026-12-07%20220434.png) | UC-1 |
| 2. Ny inlämning | ![Ny inlämning](Skärmbild%202026-12-07%20220734.png) | UC-2 |
| 3. Butikens plagg | ![Butikens plagg](Skärmbild%202026-12-07%20221217.png) | UC-3 |
| 4. Översikt per butik | ![Översikt](Skärmbild%202026-12-07%20221501.png) | UC-5 |
| 5. Grundpriser | ![Grundpriser](Skärmbild%202026-12-07%20221532.png) | UC-4 |
| 6. Användare | ![Användare](Skärmbild%202026-12-07%20221610.png) | UC-6 |
| 7. Ny användare | ![Ny användare](Skärmbild%202026-12-07%20221637.png) | UC-6 |

## Skisser på papper
Handritade skisser av de sex vyerna, ritade 2026-12-09.

| Sida | Vyer | Bild |
|---|---|---|
| 1 | 1. Inloggning, 2. Ny inlämning, 3. Butikens plagg (början) | ![Skiss sida 1](skiss-1.jpeg) |
| 2 | 3. Butikens plagg (tabell), 4. Översikt per butik, 5. Grundpriser, 6. Användare | ![Skiss sida 2](skiss-2.jpeg) |

## Story → vy
Varje user story kopplad till den vy där den syns.

| Story | Prioritet | Vy | Var i vyn |
|---|---|---|---|
| US-1.1 Logga in | Must | 1. Inloggning | E-post, lösenord och felmeddelande för inaktiverat konto |
| US-1.2 Logga ut | Must | 2–7 | Knappen "Logga ut" i menyn, finns i alla vyer efter inloggning |
| US-2.1 Registrera plagg | Must | 2. Ny inlämning | Formuläret med märke, kategori, storlek och skick |
| US-2.2 Få prisförslag | Must | 2. Ny inlämning | Prislappen med uträkningen grundpris × skickfaktor |
| US-2.3 Se min butiks plagg | Must | 3. Butikens plagg | Tabellen och statusfiltret |
| US-2.4 Markera plagg som sålt | Must | 3. Butikens plagg | Knappen "Markera sålt" |
| US-2.5 Neka plagg | Won't | Ingen vy | Ingår inte (kundsvar 7) |
| US-2.6 Justera pris med motivering | Must | 2. Ny inlämning | Fälten pris och motivering, felmeddelande vid mer än ±20 % |
| US-2.7 Flera plagg på samma inlämning | Must | 2. Ny inlämning | "Spara och registrera nästa" och listan "Den här inlämningen" |
| US-2.8 Sök plagg | Should | 3. Butikens plagg | Sökfältet |
| US-2.9 Plagg äldre än 60 dagar | Should | 3. Butikens plagg | Statusen "Till återvinning" |
| US-2.10 Ändringshistorik per plagg | Should | 3. Butikens plagg | Knappen "Historik" på sålda plagg |
| US-2.11 Bild på plagg | Could | Ingen vy i Del A | Ritas om tid finns i Del B |
| US-2.12 Streckkod på prislapp | Won't | Ingen vy | Ingår inte (kundsvar 3) |
| US-3.1 Sätta grundpris | Must | 5. Grundpriser | Fältet grundpris och knappen "Spara grundpriser" |
| US-3.2 Översikt per butik | Must | 4. Översikt per butik | Tabellen med antal, andel sålda, snittid och mål |
| US-3.3 Historik över prisändringar | Could | 5. Grundpriser | Bara raden "Senast ändrat av". Full historik har ingen vy i Del A |
| US-3.4 Exportera statistik | Won't | Ingen vy | Ingår inte |
| US-4.1 Skapa användare | Must | 6. Användare, 7. Ny användare | Formuläret "Ny användare" och felmeddelanden |
| US-4.2 Inaktivera konto | Must | 6. Användare | Knappen "Inaktivera" |
| US-4.3 Skapa butik | Should | Vyn "Butiker" i prototypen | Formuläret "Ny butik" (ingen skärmbild) |

## Designbeslut från kundsvaren

1. Tre stora knappar för plaggets skick. Jag valde att visa A, B och C som tre stora knappar eftersom registreringen sker i kassan, där personalen behöver kunna arbeta snabbt även när det är kö. När personalen har tittat på plagget och bedömt skicket kan de trycka direkt på rätt knapp. Med en rullista hade de först behövt öppna listan och sedan välja ett alternativ. Det kan verka som en liten skillnad för ett enda plagg, men om en kund lämnar in tio plagg slipper personalen öppna samma lista tio gånger. Det valet gör det lättare att nå målet att registrera varje plagg på under en minut. (Kundsvar 2 och 4)
2. Prislappen visar hur priset räknas ut. Jag valde att visa uträkningen eftersom personalen behöver kunna svara när en kund undrar hur priset har bestämts. Om kunden frågar ”Varför blev priset 70 kronor?” kan personalen använda siffrorna på skärmen och förklara det med vanliga ord. De kan till exempel säga ”Grundpriset för den här typen av plagg är 100 kronor. Med det skick som ditt plagg har bedömts ha blir prisförslaget 70 procent av grundpriset, alltså 70 kronor.” Kunden får då veta både vilket pris systemet utgår från och hur bedömningen av just deras plagg påverkar beloppet. Personalen slipper också lämna registreringen för att leta upp prisreglerna medan kunden väntar. (Kundsvar 5)
3. Knappen ”Spara och registrera nästa”. Kunden berättade att de flesta som lämnar in kläder kommer med en hel påse. Därför utformade jag registreringen så att personalen kan ta ett plagg i taget och ändå hålla ihop allt som samma person har lämnat in. Om påsen till exempel innehåller en jacka, en tröja och ett par jeans kan personalen registrera jackan, trycka på ”Spara och registrera nästa” och direkt fortsätta med tröjan. De behöver alltså inte starta en ny inlämning för varje plagg. I listan ”Den här inlämningen” kan de dessutom se vad de redan har sparat. Om de blir avbrutna i kassan kan de titta i listan och se hur långt de har kommit innan de fortsätter. (Kundsvar 2)
4. Plaggnumret visas tydligt efter registreringen. Jag valde att visa plaggnumret stort och tydligt direkt när plagget har sparats, eftersom personalens nästa steg är att skriva av numret för hand på prislappen. De kan då märka plagget medan de fortfarande har det framför sig och sedan ta upp nästa plagg ur påsen. Det är särskilt viktigt om kunden lämnar in två plagg som liknar varandra, till exempel två svarta tröjor i samma storlek men med olika skick och pris. Numret på prislappen kopplar varje tröja till rätt registrering. När en av tröjorna säljs kan personalen söka på numret och markera rätt tröja som såld. (Kundsvar 3)
