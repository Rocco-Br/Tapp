# 05 Bestellen namens een gast

**Doel:** een medewerker plaatst een bestelling voor een gast, bijvoorbeeld als de gast geen telefoon bij zich heeft (UC-07).

**Rol:** medewerker en beheerder.

## Acceptatiecriteria

- Eerst kiest de medewerker een gast uit een doorzoekbare lijst. Bij elke gast staat 18+ of "Onder 18".
- Daarna verschijnt het menu en de winkelwagen uit feature 02, met een balk "Je bestelt namens sanne (18+)" en een knop Andere gast.
- 18+-producten volgen de 18+-status van de gekozen gast, niet die van de medewerker.
- Andere gast kiezen leegt de wagen na bevestiging, als er iets in zit.
- Na het plaatsen gaat de medewerker terug naar het bord met "Bestelling #n geplaatst voor sanne". Wagen en gastkeuze zijn leeg.
- De bestelling toont op het bord en in het detail wie hem plaatste (feature 04).

## Schermen

| Scherm | Wireframes |
|---|---|
| Gast kiezen en bestellen | `10-bestellen-namens-mobiel.svg`, `10-bestellen-namens-desktop.svg` |

Staten: gastenlijst laden, geen gasten ("Er zijn nog geen gasten. Een beheerder maakt ze aan bij Gebruikers."), zoeken zonder resultaat ("Geen resultaten voor '…'"), geen event, plus de foutmeldingen van feature 02.

## Regels

- Alleen voor gebruikers met de rol Gast. De server controleert dit ook.
- Zelfde limieten als een gast: 10 stuks, 5 bestellingen per 10 s (per medewerker).

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 5a | `GET /api/guests` voor personeel: id, gebruikersnaam en 18+ van alle gasten, alfabetisch, plus test | API |
| 5b | `POST /api/orders` weigert een `GuestId` die geen gast is (400), plus test | API |
| 5c | Gast kiezen: lijst met zoeken en 18+-labels | Frontend |
| 5d | Menu en wagen hergebruiken met namens-balk, Andere gast, terug naar het bord na bestellen | Frontend |

## Ontbrekend in de API

- Gastenlijst voor medewerkers (5a).
- Controle dat er alleen voor gasten besteld wordt (5b).

## Open punten

- Geen.
