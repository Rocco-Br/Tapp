# 03 Mijn bestellingen

**Doel:** een gast ziet zijn eigen bestellingen in het lopende event en hoe ver ze zijn (UC-04).

**Rol:** gast.

## Acceptatiecriteria

- Alleen bestellingen van het lopende event, nieuwste eerst (zoals `GET /api/orders` ze al levert).
- Na het bestellen staat bovenaan "Bestelling #n geplaatst".
- Actieve bestellingen (Nieuw, In bereiding) tonen nummer, tijd, regels met opties, totaal en een voortgangsbalk Nieuw → In bereiding → Geserveerd.
- Afgeronde bestellingen (Geserveerd, Geannuleerd) staan compact eronder met statuslabel.
- De lijst ververst elke 10 seconden zolang het scherm open en zichtbaar is. Feature 12 vervangt dat door push.
- Tijden staan in de tijdzone van het toestel ("om 21:38").
- Een gast kan niets wijzigen of annuleren.

## Schermen

| Scherm | Wireframes |
|---|---|
| Mijn bestellingen | `05-mijn-bestellingen-mobiel.svg`, `05-mijn-bestellingen-desktop.svg`, `05-mijn-bestellingen-mobiel-donker.svg` |

Staten: laden, leeg ("Nog niets besteld. Kies iets uit het menu." met knop Naar menu), geen event ("Er loopt nu geen event"), ophalen mislukt (laatste lijst blijft staan, korte melding).

## Regels

- Status altijd als woord plus kleur (5.4).
- Totaal komt uit de API (`TotalCents`), niet zelf uitrekenen.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 3a | Datums als UTC met `Z` in alle API-antwoorden (EF-valueconverter of `DateTimeKind.Utc` bij lezen), plus test | API |
| 3b | Lijst met actieve en afgeronde bestellingen, voortgangsbalk, bevestigingsmelding, lege staat | Frontend |
| 3c | Elke 10 s verversen zolang de pagina zichtbaar is (`visibilitychange`) | Frontend |

## Ontbrekend in de API

- Datums komen zonder tijdzone terug, waardoor de browser ze als lokale tijd leest (3a). Dit geldt voor de hele API, ook voor events en de voorraadlog.

## Open punten

- Annuleren door de gast blijft in de backlog.
