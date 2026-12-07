# 05 – Design

## Klickbar prototyp
**Länk:** https://claude.ai/artifact/NxF2GdSUaUwdcXQ52KWqpT

Logga in genom att välja ett testkonto. Huvudflödet för varje roll går att klicka igenom:

| Roll | Huvudflöde i prototypen | User stories |
|---|---|---|
| Butikspersonal (Amira) | Ny inlämning → märke, kategori, storlek, skick → prisförslag → spara och registrera nästa → plaggnummer → butikens plagg → sök → markera sålt | US-2.1, 2.2, 2.3, 2.4, 2.6, 2.7, 2.8, 2.9 |
| Samordnare (Kim) | Översikt per butik (mål 50 % inom 30 dagar) → grundpriser → ändra och spara | US-3.1, 3.2 |
| Admin (Ahmed) | Användare → skapa konto → inaktivera konto → butiker → skapa butik | US-4.1, 4.2, 4.3 |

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

## Designbeslut från kundsvaren
- Skick visas som tre stora knappar A, B och C, så att registreringen går på under en minut (kundsvar 2 och 4).
- Prisförslaget visas med uträkningen, så att personalen kan förklara priset (kundsvar 5).
- "Spara och registrera nästa" finns eftersom kunder oftast lämnar in en hel påse (kundsvar 2).
- Plaggnumret visas tydligt så att det kan skrivas på prislappen (kundsvar 3).

*Prototypen byggdes med hjälp av Claude, se [ai-logg](../ai-logg.md).*
