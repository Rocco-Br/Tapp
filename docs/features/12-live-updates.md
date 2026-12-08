# 12 Live updates

**Doel:** wijzigingen verschijnen zonder te verversen: nieuwe bestellingen op het bord, de voortgang bij de gast, en wijzigingen in menu en event.

**Rol:** iedereen.

## Acceptatiecriteria

- De server stuurt via Server-Sent Events een seintje als er iets verandert. Het seintje bevat geen gegevens, alleen wat er veranderde. De frontend haalt daarna de betreffende lijst opnieuw op via de bestaande endpoints, dus de rechten blijven zoals ze zijn.
- Seintjes: `orders` (bestelling geplaatst of status gewijzigd), `menu` (product gewijzigd, verborgen of verwijderd), `event` (gestart of gestopt), `age-requests` (aanvraag gedaan of afgehandeld, alleen voor de beheerder).
- Live schermen: bord en detail, Mijn bestellingen, menu (inclusief overgang naar het wachtscherm als het event stopt) en de 18+-teller.
- Bord: bij een nieuwe bestelling een kort geluid, met een aan/uit-knop op het bord. Standaard uit; de keuze wordt in de browser bewaard. Geluid start pas na een klik (browserregel).
- Valt de verbinding weg, dan maakt de browser automatisch opnieuw verbinding (`EventSource`), en de 10 s-polling uit feature 03 en 04 blijft als vangnet.
- Op desktop staat bij het eventlabel een klein "Live"-teken zolang de verbinding er is.

## Schermen

Geen nieuwe schermen.

## Regels

- Alleen ingelogde gebruikers kunnen de stream openen.
- Een gast krijgt alleen `orders`, `menu` en `event`; personeel ook de rest.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 12a | `GET /api/live` (SSE, `TypedResults.ServerSentEvents`) met een singleton die seintjes doorgeeft, plus test | API |
| 12b | Seintjes versturen vanuit bestellingen, producten, events en 18+-aanvragen | API |
| 12c | Frontend: één `EventSource` in de app-basis, schermen abonneren zich en halen opnieuw op; polling blijft als vangnet | Frontend |
| 12d | Geluid bij nieuwe bestelling op het bord, met aan/uit | Frontend |

## Ontbrekend in de API

- De stream en de seintjes (12a, 12b).

## Open punten

- Achter een reverse proxy (A-03) moet buffering uit staan voor `/api/live`.
