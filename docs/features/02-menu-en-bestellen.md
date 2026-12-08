# 02 Menu en bestellen (gast)

**Doel:** een gast bekijkt het menu, stelt een winkelwagen samen en plaatst een bestelling (UC-02, UC-03).

**Rol:** gast. Het menu en de winkelwagen worden in feature 05 hergebruikt door de medewerker.

## Acceptatiecriteria

- Het menu toont de zichtbare producten, per categorie onder een kop, categorieën en producten alfabetisch (zo levert `GET /api/products` ze al).
- Categorieknoppen blijven bovenaan staan en springen naar de kop.
- Een product toont foto (of een pictogram als er geen foto is), naam, beschrijving, prijs en een 18+-label.
- Een gast zonder 18+ ziet 18+-producten wel, maar zonder +, met "Alleen 18+".
- Een product zonder opties gaat met één tik in de wagen; de + wordt een teller (− n +).
- Een product met opties opent het optievenster: per groep precies één keuze, aantal instellen, knop "Toevoegen · € …".
- Hetzelfde product met andere opties is een aparte regel in de wagen.
- De winkelwagenbalk verschijnt zodra er iets in zit, met aantal en totaal. Bij 10 stuks worden alle + uitgeschakeld en staat er "Maximaal 10 stuks per bestelling."
- De wagen wordt per gebruiker in `localStorage` bewaard en blijft staan na verversen en na een verlopen sessie.
- "Bestellen" toont een laadstatus en kan niet dubbel. Na succes is de wagen leeg en gaat de gast naar Mijn bestellingen met "Bestelling #n geplaatst" (feature 03).
- Bij een fout blijft de gast in de wagen en blijft de inhoud staan. Meldingen volgens 5.8:
  - 409 geen event: wachtscherm "Er loopt nu geen event".
  - 400 product niet beschikbaar: menu opnieuw ophalen, regels waarvan het product ontbreekt krijgen "Niet meer beschikbaar".
  - 403 18+: "Deze bestelling bevat 18+-producten."
  - 429: "Even rustig aan, probeer het zo opnieuw."
  - Geen verbinding: "Geen verbinding. Je bestelling is niet verstuurd." met Opnieuw.
- Loopt er geen event (`GET /api/events/current` geeft 404), dan ziet de gast het wachtscherm in plaats van het menu.

## Schermen

| Scherm | Wireframes |
|---|---|
| Menu | `02-menu-mobiel.svg`, `02-menu-desktop.svg`, `02-menu-mobiel-donker.svg` (gast onder 18) |
| Winkelwagen | `03-winkelwagen-mobiel.svg`, `03-winkelwagen-desktop.svg` (met fout) |
| Opties kiezen | `04-opties-mobiel.svg`, `04-opties-desktop.svg` |
| Geen event | `07-geen-event-mobiel.svg`, `07-geen-event-desktop.svg` |

Staten: menu laden, menu leeg ("Er staat nog niets op het menu"), wagen leeg (balk verborgen), versturen, fouten hierboven.

## Regels

- Maximaal 10 stuks per bestelling, maximaal 5 bestellingen per 10 seconden (server).
- Prijzen in centen, getoond als `€ 3,50`.
- Opties hebben geen meerprijs.
- De prijs in de wagen komt altijd uit het laatst opgehaalde menu, niet uit wat er bij het toevoegen gold.
- 18+ wordt door de server gecontroleerd; de UI is alleen een hulp.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 2a | Menu tonen: categorieknoppen, koppen, productrijen, 18+-label en "Alleen 18+" | Frontend |
| 2b | Winkelwagen-store (per gebruiker in `localStorage`), + en teller in het menu, winkelwagenbalk | Frontend |
| 2c | Winkelwagen openen (venster mobiel, kolom desktop): aantallen, regel verwijderen, totaal, teller "x van max. 10" | Frontend |
| 2d | Optievenster: één keuze per groep, aantal, toevoegen | Frontend |
| 2e | Bestellen: versturen, laadstatus, alle foutmeldingen, wachtscherm bij geen event, door naar Mijn bestellingen | Frontend |

## Ontbrekend in de API

Niets. De 400 bij een niet-beschikbaar product noemt het product niet; de frontend lost dat op door het menu opnieuw op te halen.

## Open punten

- Geen.
