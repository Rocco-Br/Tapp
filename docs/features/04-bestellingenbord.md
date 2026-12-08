# 04 Bestellingenbord en detail

**Doel:** medewerkers zien alle bestellingen van het lopende event en zetten ze een stap verder (UC-05, UC-06).

**Rol:** medewerker en beheerder.

## Acceptatiecriteria

- Drie kolommen (desktop) of tabs met teller (mobiel): Nieuw, In bereiding, Geserveerd.
- Een kaart toont nummer, gastnaam en wachttijd ("2 min geleden"). Na 10 minuten in Nieuw of In bereiding kleurt de wachttijd amber.
- Een bestelling die sinds de vorige verversing binnenkwam, krijgt een groene stip.
- Nieuw en In bereiding: oudste bovenaan. Geserveerd en Geannuleerd delen de laatste kolom, nieuwste bovenaan, de laatste 5 met "Toon alle n".
- Het bord ververst elke 10 seconden zolang het zichtbaar is (feature 12 vervangt dat).
- Een tik op een kaart opent het detail: nummer, status, gast, tijd, wie de bestelling plaatste, regels met opties en prijs, totaal.
- In het detail: knop voor de volgende stap (Start bereiding, Geserveerd), Annuleren na bevestiging, en één stap terug (In bereiding → Nieuw, Geserveerd → In bereiding).
- Geannuleerd is definitief.
- Desktop: detail als paneel rechts, bord blijft zichtbaar. Mobiel: eigen pagina met terugknop.
- Knop "Bestellen namens gast" naar feature 05.

## Schermen

| Scherm | Wireframes |
|---|---|
| Bord | `08-bord-mobiel.svg`, `08-bord-desktop.svg`, `08-bord-desktop-donker.svg` (lege kolom) |
| Detail | `09-bestelling-detail-mobiel.svg`, `09-bestelling-detail-desktop.svg` |

Staten: laden, lege kolom ("Geen nieuwe bestellingen. Nieuwe bestellingen verschijnen hier vanzelf."), geen event ("Er loopt nu geen event" met link naar Events voor de beheerder), status wijzigen mislukt (melding, status blijft staan).

## Regels

- Alleen het lopende event.
- Overgangen: Nieuw ↔ In bereiding ↔ Geserveerd, en vanuit Nieuw of In bereiding naar Geannuleerd. De server controleert dit.
- Annuleren boekt geen voorraad terug (grove telling, zie UC-03).

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 4a | `GuestName` en `PlacedByName` in `OrderDto` (ook voor Mijn bestellingen en statistieken), plus test | API |
| 4b | `PATCH /api/orders/{id}/status` alleen toegestane overgangen, anders 409, plus tests | API |
| 4c | Bord: kolommen/tabs, kaarten, wachttijd, stip, lege staat, 10 s verversen | Frontend |
| 4d | Detail: paneel of pagina, regels en totaal, volgende stap, terug, annuleren met bevestiging | Frontend |

## Ontbrekend in de API

- Namen van gast en plaatser in de bestelling (4a).
- Controle op statusovergangen; nu mag elke status naar elke status (4b).

## Open punten

- Keuken/bar-splitsing is naar Later verschoven.
