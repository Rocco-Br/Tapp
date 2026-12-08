# 07 Producten

**Doel:** de beheerder beheert het menu: producten, foto's, optiegroepen en wat ze van de voorraad verbruiken (UC-08).

**Rol:** beheerder.

## Acceptatiecriteria

- Lijst per categorie, alfabetisch, met naam, prijs, 18+ en zichtbaarheid. Verborgen producten zijn gedempt met het label "Verborgen".
- Formulier: foto, naam, beschrijving, categorie (tekstveld met bestaande categorieën als suggestie), prijs in euro's, schakelaars 18+ en Verborgen.
- Voorraadverbruik: één of meer voorraaditems met hoeveelheid (bijvoorbeeld Cola 1 fles, of Rum 40 ml en Cola 200 ml).
- Optiegroepen: groep met naam en minimaal één optie; elke optie kan eigen voorraadverbruik hebben (bijvoorbeeld Zero: 1 fles Cola Zero).
- Foto uploaden (jpg, png of webp tot 2 MB) en vervangen. Voorbeeld direct zichtbaar.
- Verwijderen na bevestiging, met de tip "Liever verbergen? Dan kun je hem later terugzetten." Oude bestellingen houden hun naam en prijs.
- Na opslaan "Product opgeslagen". Fouten bij het veld ("Vul een naam in.", "Vul een prijs in.").
- Desktop: tabel links, formulier rechts. Mobiel: lijst, formulier als eigen pagina.

## Schermen

| Scherm | Wireframes |
|---|---|
| Producten | `12-producten-mobiel.svg`, `12-producten-desktop.svg` |
| Productformulier | `13-product-formulier-mobiel.svg` (desktop: rechts in `12-producten-desktop.svg`) |

Staten: laden, leeg ("Nog geen producten." met knop Nieuw), opslaan bezig, upload te groot of verkeerd type.

## Regels

- Prijs ≥ 0, ingevoerd als `3,50` en verstuurd in centen.
- Een nieuw product moet eerst opgeslagen zijn voordat er een foto bij kan (het upload-endpoint vraagt een id). Het formulier slaat dus eerst op en uploadt daarna.
- Ids van optiegroepen en opties blijven gelijk bij wijzigen; de frontend stuurt ze terug.

## Bouwstappen

| Stap | Wat | Soort |
|---|---|---|
| 7a | Productlijst per categorie met labels | Frontend |
| 7b | Formulier met gewone velden, toevoegen, wijzigen, verwijderen | Frontend |
| 7c | Foto uploaden en vervangen | Frontend |
| 7d | Voorraadverbruik van het product | Frontend |
| 7e | Optiegroepen en opties met eigen voorraadverbruik | Frontend |

## Ontbrekend in de API

Niets.

## Open punten

- Geen.
