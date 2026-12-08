# 01 App-basis, inloggen en account

**Doel:** iedereen kan inloggen, komt op het juiste startscherm voor zijn rol, ziet de navigatie van zijn rol en kan zijn account bekijken. Dit is de basis waar alle andere features op bouwen.

**Rol:** iedereen (gast, medewerker, beheerder).

## Acceptatiecriteria

- Een niet-ingelogde gebruiker komt op elk adres op het inlogscherm.
- Na inloggen gaat een gast naar het menu en een medewerker of beheerder naar het bestellingenbord.
- Een verkeerd wachtwoord geeft "Gebruikersnaam of wachtwoord klopt niet. Probeer het opnieuw." Er staat geen teller met resterende pogingen.
- Na 5 foute pogingen is het account 5 minuten geblokkeerd en ziet de gebruiker "Te veel pogingen. Probeer het over een paar minuten opnieuw."
- Een verlopen sessie (401 op welk verzoek dan ook) stuurt naar inloggen met "Je bent uitgelogd. Log opnieuw in." De winkelwagen blijft bewaard.
- De navigatie hangt af van de rol en de breedte (tabbalk onder 64rem, bovenbalk daarboven), zie ontwerp 5.2.
- Op desktop staat rechtsboven het lopende event of "Geen event".
- Account toont gebruikersnaam, rol en 18+. De gebruiker kiest licht of donker, wijzigt zijn wachtwoord en logt uit.
- Licht is de standaard. De keuze voor donker wordt in de browser bewaard en geldt direct, zonder te knipperen bij het laden.

## Schermen

| Scherm | Wireframes |
|---|---|
| Inloggen | `01-inloggen-mobiel.svg`, `01-inloggen-desktop.svg` |
| Account | `06-account-mobiel.svg`, `06-account-desktop.svg` |
| Meer (beheerder, mobiel) | `16-meer-mobiel.svg` |
| Navigatie | Tabbalk en bovenbalk op elk wireframe |

Staten: inloggen bezig (knop met laadstatus, niet dubbel te klikken), fout, geblokkeerd, sessie verlopen.

## Regels

- Wachtwoord: minimaal 6 tekens, verder geen eisen (zie `AuthSetup`).
- Wachtwoord wijzigen vraagt het huidige wachtwoord en twee keer het nieuwe.
- De gebruikersnaam is niet te wijzigen.
- Alles in het Nederlands.

## Bouwstappen

Eén stap is één subchat en één PR.

| Stap | Wat | Soort |
|---|---|---|
| 1a | `POST /api/auth/login` geeft 423 bij een geblokkeerd account (`result.IsLockedOut`), plus test | API |
| 1b | `POST /api/auth/password` (huidig en nieuw wachtwoord) voor de ingelogde gebruiker, plus tests | API |
| 1c | Basis frontend: kleurvariabelen uit 5.4 en lettergroottes uit 5.5 in `app.css`, API-client met cookies die bij 401 naar `/inloggen` stuurt, sessie uit `GET /api/auth/me` | Frontend |
| 1d | Navigatie per rol: tabbalk, bovenbalk met eventlabel, en het Meer-scherm voor de beheerder | Frontend |
| 1e | Inlogscherm met fout- en blokkademelding en doorsturen per rol | Frontend |
| 1f | Account-scherm: gegevens tonen en uitloggen | Frontend |
| 1g | Weergave licht of donker (`data-theme` op `<html>`, keuze in `localStorage`) | Frontend |
| 1h | Wachtwoord wijzigen op het account-scherm | Frontend |

## Ontbrekend in de API

- Aparte status bij blokkade (1a).
- Endpoint om het eigen wachtwoord te wijzigen (1b).

## Open punten

- De lokale WIP-commit op `features/frontend-basis` bevat al een API-client, navigatie en een thema-helper. Stap 1c en 1d mogen die als startpunt gebruiken, maar de kleuren moeten naar het nieuwe schema.
- De wireframe van Account heeft nog geen blok voor wachtwoord wijzigen en de 18+-aanvraag (feature 10).
