# 09 Gebruikers

**Doel:** de beheerder maakt accounts aan voor gasten en personeel en beheert hun rol, 18+ en wachtwoord (UC-11).

**Rol:** beheerder.

## Acceptatiecriteria

- Lijst alfabetisch met gebruikersnaam, rol en 18+, met een zoekveld op naam.
- Nieuw: gebruikersnaam, wachtwoord (met Tonen), rol (Gast, Medewerker, Beheerder), schakelaar 18+.
- Wijzigen: rol en 18+. De gebruikersnaam is alleen-lezen.
- Nieuw wachtwoord instellen voor een bestaande gebruiker, met Tonen.
- Verwijderen na bevestiging. Heeft de gebruiker bestellingen, dan is de knop uitgeschakeld met "Kan niet: … heeft al bestellingen geplaatst."
- De beheerder kan zijn eigen account hier niet wijzigen of verwijderen; dat formulier is alleen-lezen met een verwijzing naar Account.
- Na opslaan "Gebruiker opgeslagen". Fouten bij het veld: naam bestaat al, wachtwoord korter dan 6 tekens.
- Desktop: tabel links, formulier rechts. Mobiel: lijst, formulier als eigen pagina.

## Schermen

| Scherm | Wireframes |
|---|---|
| Gebruikers | `15-gebruikers-mobiel.svg`, `15-gebruikers-desktop.svg` |

Staten: laden, zoeken zonder resultaat, opslaan bezig, fouten hierboven.

## Regels

- Wachtwoord minimaal 6 tekens.
- Identity-foutcodes (`DuplicateUserName`, `PasswordTooShort`) worden in de frontend naar Nederlandse meldingen vertaald.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 9a | `HasOrders` in `UserDto`, zodat de lijst weet wanneer verwijderen niet kan, plus test | API |
| 9b | `POST /api/users/{id}/password` (beheerder zet nieuw wachtwoord), niet voor zichzelf, plus tests | API |
| 9c | Lijst met zoeken | Frontend |
| 9d | Aanmaken en wijzigen (rol, 18+), eigen account alleen-lezen | Frontend |
| 9e | Verwijderen met bevestiging en uitleg bij bestellingen | Frontend |
| 9f | Nieuw wachtwoord instellen | Frontend |

## Ontbrekend in de API

- Of een gebruiker bestellingen heeft (9a). Zonder dat weet de frontend het pas na een mislukte delete.
- Wachtwoord resetten door de beheerder (9b).

## Open punten

- Geen.
