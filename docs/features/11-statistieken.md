# 11 Statistieken per event

**Doel:** de beheerder ziet na of tijdens een event wat er besteld en verbruikt is.

**Rol:** beheerder.

## Acceptatiecriteria

- Bereikbaar via Events: bij het lopende event en bij elk eerder event.
- Kerncijfers als tegels: aantal bestellingen, aantal stuks, totaalbedrag, aantal geannuleerd.
- Per product: aantal en bedrag, hoogste eerst. De top 10 ook als horizontale balken (CSS, geen bibliotheek).
- Per gast: aantal stuks en bedrag, hoogste eerst.
- Voorraadverbruik: per voorraaditem hoeveel er door bestellingen van dit event is afgeboekt, met eenheid.
- Geannuleerde bestellingen tellen niet mee, behalve in hun eigen tegel.
- Een product of gast die intussen verwijderd is, staat er nog met de naam van toen.

## Schermen

Geen wireframe. Opbouw zoals de andere beheerschermen: titel met eventnaam en datum, tegels, dan de tabellen onder elkaar (mobiel) of twee naast elkaar (desktop).

Staten: laden, event zonder bestellingen ("In dit event is nog niets besteld."), event niet gevonden.

## Regels

- Bedragen uit de prijs die op de bestelregel is vastgelegd, niet uit de huidige productprijs.
- Productregels groeperen op `ProductId` met de laatst bekende naam; opties tellen niet apart.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 11a | Afboeking per bestelling vastleggen (tabel `OrderStock`: bestelling, voorraaditem, hoeveelheid) bij plaatsen, migratie, plus test | API |
| 11b | `GET /api/events/{id}/stats` met kerncijfers, per product, per gast en voorraadverbruik, plus tests | API |
| 11c | Statistiekenscherm met tegels en tabellen | Frontend |
| 11d | Balkgrafiek top 10 producten | Frontend |

## Ontbrekend in de API

- De afboeking per bestelling wordt nu niet bewaard. Uit de bestelregels is het verbruik niet terug te rekenen, omdat recepten kunnen veranderen en opties alleen als tekst zijn opgeslagen (11a). Verbruik telt pas vanaf het moment dat 11a live is.
- Het statistieken-endpoint (11b). Namen van gasten komen uit 4a.

## Open punten

- CSV-export blijft in de backlog.
