# 06 Voorraad

**Doel:** de beheerder houdt de voorraad bij en ziet wat bijna op is; medewerkers kunnen meekijken (UC-09).

**Rol:** beheerder (beheren), medewerker (alleen kijken).

## Acceptatiecriteria

- Lijst van voorraaditems, alfabetisch, met eenheid en hoeveelheid. Items op of onder hun drempel krijgen het rode label "Bijna op".
- Medewerker: alleen de lijst, geen knoppen.
- Beheerder: Nieuw item (naam, eenheid, drempel), item wijzigen en verwijderen.
- Een nieuw item begint op 0; de hoeveelheid verandert alleen via een correctie.
- Correctie: aantal met + of −, reden uit snelle knoppen (Aangevuld, Kapot, Weggegooid, Telling) of eigen tekst. Na opslaan "Voorraad bijgewerkt".
- Mutatielog per item: datum en tijd, verschil (+/−), reden, wie. Nieuwste eerst.
- Verwijderen kan niet als een product of optie het item gebruikt: "Kan niet: dit item wordt gebruikt door een product."
- Desktop: tabel links, gekozen item met correctie en log rechts. Mobiel: lijst, item opent als eigen pagina.

## Schermen

| Scherm | Wireframes |
|---|---|
| Voorraad | `11-voorraad-mobiel.svg`, `11-voorraad-desktop.svg` |

Staten: laden, leeg ("Nog geen voorraaditems." met knop Nieuw voor de beheerder), correctie onder 0 ("De voorraad kan niet onder 0"), veld leeg ("Vul een naam in.").

## Regels

- Hele getallen (flessen, stuks, ml).
- Drempel standaard 5, per item in te stellen.
- Bestellingen boeken automatisch af en stoppen op 0 (UC-03); dat komt niet in de mutatielog.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 6a | `LowAt` (drempel, standaard 5) op `StockItem`, in request en DTO, migratie, plus test | API |
| 6b | Voorraadlijst met "Bijna op", alleen-lezen voor medewerker | Frontend |
| 6c | Item toevoegen, wijzigen en verwijderen (beheerder) | Frontend |
| 6d | Correctie met plus/min en snelle redenen | Frontend |
| 6e | Mutatielog per item | Frontend |

## Ontbrekend in de API

- Drempel per item (6a).

## Open punten

- Geen.
