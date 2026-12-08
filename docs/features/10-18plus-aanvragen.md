# 10 18+-aanvragen

**Doel:** een gast zonder 18+ kan 18+ aanvragen; de beheerder keurt goed of af na een ID-controle.

**Rol:** gast (aanvragen), beheerder (keuren).

## Acceptatiecriteria

- Een gast zonder 18+ ziet op Account de knop "Ik ben 18+, vraag aan", en in het menu bij "Alleen 18+" een link naar dezelfde actie.
- Na aanvragen: "Aanvraag verstuurd. De bar controleert je ID." De knop wordt "Aanvraag loopt".
- Hooguit één open aanvraag per gast.
- Na afwijzen ziet de gast "Afgewezen" op Account en kan opnieuw aanvragen.
- Na goedkeuren is de gast 18+; het menu toont de + bij 18+-producten na de volgende keer laden van `/api/auth/me`.
- Bovenaan Gebruikers staat een blok "Aanvragen" met naam en tijd, en Goedkeuren of Afwijzen. Zonder aanvragen is het blok weg.
- In de navigatie staat een teller bij Gebruikers (desktop) of Meer (mobiel) zolang er aanvragen zijn.

## Schermen

Geen eigen wireframe. Het blok staat bovenaan `15-gebruikers-*.svg`, de knop op `06-account-*.svg`.

Staten: aanvragen bezig, aanvraag loopt, afgewezen, goedgekeurd (knop weg, label 18+).

## Regels

- Alleen een gast zonder 18+ kan aanvragen (server controleert).
- Goedkeuren zet `Is18Plus` aan en wist de aanvraag. Afwijzen zet de aanvraag op Afgewezen.
- De beheerder kan 18+ ook zonder aanvraag aanzetten via feature 09; dat wist een open aanvraag.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 10a | Veld `AgeRequest` (Geen, Open, Afgewezen) op `AppUser`, migratie; in `/api/auth/me` en `UserDto` | API |
| 10b | `POST /api/auth/age-request` (gast), `POST /api/users/{id}/age-request/approve` en `/reject` (beheerder), plus tests | API |
| 10c | Aanvragen op Account en link in het menu | Frontend |
| 10d | Blok Aanvragen op Gebruikers en teller in de navigatie | Frontend |

## Ontbrekend in de API

- Alles: veld, aanvragen, goedkeuren en afwijzen (10a, 10b).

## Open punten

- De teller ververst pas bij navigeren of na feature 12; geen eigen polling.
