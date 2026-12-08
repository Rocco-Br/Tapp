# 08 Events

**Doel:** de beheerder start en stopt een event; bestellen kan alleen tijdens een lopend event (UC-10).

**Rol:** beheerder.

## Acceptatiecriteria

- Loopt er een event: naam, starttijd, aantal bestellingen en de knop "Event stoppen".
- Stoppen vraagt bevestiging. Staan er nog open bestellingen (Nieuw of In bereiding), dan noemt de bevestiging het aantal ("Er staan nog 3 open bestellingen"). Ze blijven zoals ze zijn.
- Loopt er geen event: waarschuwing "Er loopt nu geen event. Gasten kunnen niet bestellen." en het formulier om er een te starten.
- Starten: naam plus keuze "Voorraad meenemen" (standaard) of "Voorraad op 0 zetten". Bij op 0 staat erbij dat elk item een regel in de mutatielog krijgt.
- Na starten of stoppen een korte melding ("Event gestart").
- Eerdere events onder elkaar: naam, datum en duur. Een klik opent de statistieken (feature 11).
- De naam van een event is na het starten niet te wijzigen.

## Schermen

| Scherm | Wireframes |
|---|---|
| Events | `14-events-mobiel.svg` (lopend), `14-events-desktop.svg` (geen event, startformulier) |

Staten: laden, nog nooit een event ("Nog geen events."), naam leeg ("Vul een naam in."), 409 al een event gestart door iemand anders ("Er loopt al een event." en scherm verversen).

## Regels

- Er loopt hooguit één event (de server dwingt dit af).
- Het aantal open bestellingen telt de frontend uit `GET /api/orders`.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 8a | Lopend event tonen en stoppen met bevestiging | Frontend |
| 8b | Startformulier met voorraadkeuze | Frontend |
| 8c | Lijst met eerdere events (klikbaar zodra feature 11 er is) | Frontend |

## Ontbrekend in de API

Niets.

## Open punten

- Geen.
