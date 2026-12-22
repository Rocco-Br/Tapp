# Tapp: analyse- en ontwerpdocument

Avans Deeltijd Informatica, opdracht validering eerste leerjaar.
Versie 1.0, november 2026.

## Inhoud

1. [Inleiding](#1-inleiding)
2. [Analyse van eisen en wensen](#2-analyse-van-eisen-en-wensen)
3. [Kwaliteitscriteria en validatie](#3-kwaliteitscriteria-en-validatie)
4. [Functioneel ontwerp](#4-functioneel-ontwerp)
5. [Interactieontwerp](#5-interactieontwerp)
6. [Databaseontwerp](#6-databaseontwerp)
7. [Technisch ontwerp (UML)](#7-technisch-ontwerp-uml)
8. [Aanbevelingen](#8-aanbevelingen)

---

## 1. Inleiding

### 1.1 Aanleiding

Op een thuisfeest of een kleine horecavond loopt de gastheer de hele avond rond om te vragen wat mensen willen drinken. Bestellingen worden vergeten, niemand weet wat er nog op voorraad is en achteraf is niet te zien wie wat heeft gehad. Tapp lost dat op: gasten bestellen zelf vanaf hun telefoon, medewerkers zien de bestellingen binnenkomen en de voorraad loopt automatisch mee.

### 1.2 Doel van het systeem

Tapp is een webapplicatie waarmee:

- gasten het menu bekijken en zelf bestellingen plaatsen;
- medewerkers bestellingen zien en de status bijwerken (nieuw, in bereiding, geserveerd, geannuleerd);
- de beheerder producten, voorraad, events en gebruikers onderhoudt (CRUD);
- alle gebruikers eerst moeten inloggen, zodat iedere bestelling aan een persoon hangt.

### 1.3 Afbakening

- Schaal: thuisgebruik, maximaal circa 50 gasten per event (meestal rond de 25).
- Geen betalingen. Wel wordt de prijs per bestelregel vastgelegd, zodat betalen later kan worden toegevoegd zonder de historie te herschrijven.
- Eén locatie. Meerdere locaties zijn een mogelijke uitbreiding.
- Taal van de interface: Nederlands.

### 1.4 Leeswijzer

Hoofdstuk 2 en 3 beschrijven *wat* het systeem moet doen en hoe we controleren dat het goed is. Hoofdstuk 4 en 5 beschrijven hoe de gebruiker ermee werkt. Hoofdstuk 6 en 7 beschrijven hoe het technisch in elkaar zit: eerst de database in drie stappen (conceptueel, relationeel, DDL), daarna de UML-diagrammen. Hoofdstuk 8 sluit af met aanbevelingen.

Alle diagrammen staan als PlantUML-bron in [`docs/diagrams`](diagrams), met een geëxporteerde PNG ernaast. Na een wijziging worden de PNG's opnieuw gemaakt met `plantuml -tpng docs/diagrams/*.puml`. De wireframes staan als SVG in [`docs/wireframes`](wireframes) en worden gemaakt met `python3 docs/wireframes/genereer.py`.

---

## 2. Analyse van eisen en wensen

### 2.1 Belanghebbenden en rollen

| Rol | Wie | Belang |
|---|---|---|
| Beheerder (admin) | De gastheer of eigenaar | Overzicht over voorraad en bestellingen, regie over wie wat mag bestellen |
| Medewerker (employee) | Helpers achter de bar of in de keuken | Snel zien wat er gemaakt moet worden, status bijwerken, namens gasten bestellen |
| Gast (guest) | Bezoekers van het feest | Zonder wachten bestellen vanaf de eigen telefoon, zien wanneer de bestelling klaar is |

De beheerder is tegelijk opdrachtgever. De eisen zijn verzameld door het huidige verloop van een feest uit te schrijven (wie vraagt wat, waar gaat het mis) en dat met de opdrachtgever te bespreken. De volledige featurelijst staat in [FEATURES.md](FEATURES.md). Hieronder staat de versie die voor deze opdracht is geprioriteerd.

### 2.2 Functionele eisen

Prioriteit volgens MoSCoW: **M**ust, **S**hould, **C**ould, **W**on't (nu niet). De Must-eisen vormen samen de MVP. De volgorde van bouwen staat in [FEATURES.md](FEATURES.md).

| ID | Eis | Rol | Prio | Status |
|---|---|---|---|---|
| FE-01 | Gebruikers loggen in met gebruikersnaam en wachtwoord en kunnen uitloggen | Alle | M | Gebouwd |
| FE-02 | Er is geen openbare registratie: de beheerder maakt accounts aan, kiest de rol en geeft aan of iemand 18+ is | Admin | M | Gebouwd |
| FE-03 | De beheerder kan gebruikers bekijken, wijzigen (naam, rol, 18+), een nieuw wachtwoord geven en verwijderen | Admin | M | Gebouwd |
| FE-04 | De beheerder beheert producten: naam, omschrijving, categorie, prijs, foto, 18+, verborgen | Admin | M | Gebouwd, foto gepland |
| FE-05 | Een product kan optiegroepen hebben (bijvoorbeeld "Type: Zero of Normaal"); de gast kiest precies één optie per groep | Admin, gast | S | Gebouwd |
| FE-06 | De beheerder beheert voorraaditems (naam, eenheid) en past de hoeveelheid aan met een reden; iedere aanpassing wordt gelogd | Admin | M | Gebouwd |
| FE-07 | Een product of optie verbruikt één of meer voorraaditems met een vaste hoeveelheid; bij een bestelling wordt dat automatisch afgeboekt | Systeem | M | Gebouwd |
| FE-08 | De beheerder start en stopt een event; bij het starten kiest de beheerder "voorraad meenemen" of "leeg beginnen" | Admin | M | Gebouwd |
| FE-09 | Een gast plaatst een bestelling voor zichzelf binnen het lopende event | Gast | M | Gebouwd |
| FE-10 | Een medewerker plaatst een bestelling namens een gast | Medewerker | S | Gebouwd |
| FE-11 | Producten met 18+ kunnen alleen besteld worden voor gasten met 18+, ook als een medewerker de bestelling plaatst | Systeem | M | Gebouwd |
| FE-12 | Een gast ziet de eigen bestellingen met status; medewerkers zien alle bestellingen van het lopende event | Alle | M | Gebouwd |
| FE-13 | Medewerkers wijzigen de status van een bestelling | Medewerker | M | Gebouwd |
| FE-14 | De interface voor al het bovenstaande, bruikbaar op telefoon en laptop | Alle | M | Gebouwd |
| FE-15 | Bestellingen en statuswijzigingen verschijnen live, zonder te verversen | Alle | C | Gepland |
| FE-16 | Indicatie van lage voorraad | Admin | M | Gebouwd |
| FE-17 | Een gast zonder 18+ kan 18+ aanvragen; de beheerder keurt goed of af | Gast, admin | C | Gepland |
| FE-18 | Statistieken per event: top-producten, totaal per gast, voorraadverbruik | Admin | C | Gepland |
| FE-19 | Aparte wachtrijen voor bar en keuken | Medewerker | W | Later |
| FE-20 | Inloggen met QR-code of magic link | Gast | C | Later |
| FE-21 | Betalen of een openstaande rekening per gast | Gast, admin | W | Later |

### 2.3 Niet-functionele eisen

| ID | Eis | Toelichting |
|---|---|---|
| NFE-01 | Alle bedrijfsregels (18+, voorraad, rechten) worden op de server afgedwongen | De interface is nooit te vertrouwen |
| NFE-02 | Wachtwoorden worden gehasht opgeslagen; na herhaald mislukt inloggen volgt een tijdelijke blokkade | Via ASP.NET Core Identity |
| NFE-03 | Maximaal 5 bestellingen per 10 seconden per gebruiker en maximaal 10 stuks per bestelling | Spam voorkomen, "20 bier in één seconde". Dezelfde bestelling opnieuw versturen telt niet mee |
| NFE-04 | De site werkt op schermen vanaf 320 px breed tot desktop (responsive) | Gasten gebruiken hun telefoon |
| NFE-05 | HTML valideert zonder fouten bij validator.w3.org, CSS bij jigsaw.w3.org | Eis uit de opdracht |
| NFE-06 | Opmaak staat los van de HTML in eigen CSS-bestanden | Eis uit de opdracht |
| NFE-07 | Een API-verzoek reageert binnen 300 ms bij 50 gelijktijdige gebruikers op een gewone laptop | Ruim voldoende voor een feest |
| NFE-08 | Het hele systeem start met één commando (`docker compose up`): frontend, API en database elk in een eigen container, de data en de inlogsleutels op een volume | Eenvoudig te installeren en te back-uppen; na een update blijft iedereen ingelogd |
| NFE-09 | Prijzen en voorraad zijn gehele getallen (centen, stuks, ml) | Geen afrondingsfouten |
| NFE-10 | Tekstcontrast voldoet aan WCAG 2.1 AA (minimaal 4,5:1) | Leesbaar in een donkere ruimte |
| NFE-11 | Een bestelling die na een weggevallen verbinding opnieuw wordt verstuurd, wordt maar één keer opgeslagen | Op een feest is de wifi niet altijd betrouwbaar |

---

## 3. Kwaliteitscriteria en validatie

### 3.1 Kwaliteitscriteria

De criteria zijn ingedeeld volgens de kwaliteitskenmerken van ISO 25010. Per criterium staat hoe we het meten.

| Kenmerk | Criterium | Hoe gevalideerd |
|---|---|---|
| Functionele geschiktheid | Alle Must-eisen werken zoals beschreven | Acceptatietests (3.3) en geautomatiseerde API-tests |
| Functionele correctheid | Voorraad na een bestelling = voorraad ervoor − (hoeveelheid × aantal), nooit onder 0 | xUnit-test `Place_deducts_product_and_option_stock_floored_at_zero_without_logging` |
| Beveiliging | Een gast kan geen beheerfuncties aanroepen; zonder login zijn alle gegevens afgeschermd (401/403) | xUnit-tests per onderdeel met gast-, medewerker- en admin-account |
| Beveiliging | 18+-producten zijn niet te bestellen voor een gast zonder 18+ | xUnit-test `Place_by_staff_checks_18_plus_on_the_guest` |
| Betrouwbaarheid | Dezelfde bestelling twee keer versturen geeft één bestelling | xUnit-test `Place_again_with_the_same_key_returns_the_first_order_and_deducts_stock_once` en Vitest-tests van de winkelwagen |
| Betrouwbaarheid | Gegevens blijven consistent: geen bestelling zonder event, geen bestelregel zonder bestelling | Foreign key constraints in de database (hoofdstuk 6) |
| Bruikbaarheid | Een gast plaatst een eerste bestelling binnen 30 seconden na inloggen, zonder uitleg | Gebruikerstest met 3 personen die de app nog niet kennen |
| Bruikbaarheid | Alle knoppen zijn minimaal 44 × 44 px op mobiel | Controle in de browser-devtools |
| Toegankelijkheid | Contrast ≥ 4,5:1, alle formuliervelden hebben een label, één `h1` per pagina | Kleurwaarden in 5.4, Lighthouse-toegankelijkheidsscore ≥ 90 |
| Onderhoudbaarheid | Code volgt de lagen uit het klassendiagram (7.1); geen databasecode in de views | Code review per pull request |
| Overdraagbaarheid | `docker compose up` op een schone machine levert een werkende app | Handmatige test vóór oplevering |
| Prestatie | NFE-07 | Belastingtest met 50 virtuele gebruikers |

### 3.2 Definition of Done

Een onderdeel (user story of feature) is af als:

1. de code via een pull request op `main` is gemerged, na review;
2. de geautomatiseerde tests (`dotnet test` en `npm test`) slagen en er tests zijn voor nieuwe bedrijfsregels;
3. de server elke invoer valideert en bij fouten een duidelijke statuscode geeft (400, 401, 403, 404, 409);
4. de pagina's van het onderdeel in de lijst van `npm run validate:html` staan en daar zonder fouten doorheen komen, en de CSS zonder fouten door de W3C CSS-validator komt;
5. de pagina's werken op 360 px (mobiel) en 1280 px (desktop) breed;
6. dit ontwerpdocument nog klopt met wat er gebouwd is, of is bijgewerkt.

### 3.3 Acceptatie- en testcriteria

| Test | Eis | Gegeven | Wanneer | Dan |
|---|---|---|---|---|
| T-01 | FE-01 | Gebruiker `anna` met wachtwoord `secret1` | Anna logt in met een fout wachtwoord | Melding "Gebruikersnaam of wachtwoord klopt niet", geen toegang (401) |
| T-02 | FE-02 | Ingelogd als gast | De gast probeert een gebruiker aan te maken | Geweigerd (403) |
| T-03 | FE-05 | Cola heeft optiegroep Type met Zero en Normaal | Gast bestelt Cola zonder optie | Geweigerd (400): "kies precies één optie per groep" |
| T-04 | FE-07 | Voorraad cola zero = 10 | Gast bestelt 2× Cola Zero | Voorraad cola zero = 8, cola normaal ongewijzigd |
| T-05 | FE-08 | Er loopt al een event | Admin start een tweede event | Geweigerd (409) |
| T-06 | FE-09 | Er loopt geen event | Gast bestelt | Geweigerd (409): "geen lopend event" |
| T-07 | FE-11 | Gast zonder 18+, product Bier is 18+ | Medewerker bestelt Bier namens deze gast | Geweigerd (403), voorraad ongewijzigd |
| T-08 | FE-12 | Anna en Bert hebben elk een bestelling | Bert opent "Mijn bestellingen" | Bert ziet alleen de eigen bestelling |
| T-09 | FE-13 | Bestelling #12 is "Nieuw" | Gast probeert de status te wijzigen | Geweigerd (403); een medewerker kan het wel |
| T-10 | FE-06 | Voorraaditem wordt gebruikt door een product | Admin verwijdert het voorraaditem | Geweigerd (409); na verwijderen van het product lukt het wel |
| T-11 | NFE-03 | Gast plaatst 7 bestellingen binnen 10 seconden | | De eerste 5 slagen, de andere 2 krijgen 429 |
| T-12 | NFE-05 | De pagina's van elke rol, met inhoud | De HTML gaat door `html-validate` en de CSS door de W3C-validator | 0 fouten |
| T-13 | NFE-11 | Gast heeft net besteld, maar het antwoord kwam niet aan | De app stuurt de bestelling met dezelfde sleutel nog een keer | Eén bestelling, voorraad één keer afgeboekt, de gast krijgt het eerste bestelnummer |

T-01 t/m T-11 en T-13 zijn geautomatiseerd als xUnit-integratietests in `api/Tapp.Api.Tests`. Die tests starten de echte API met een tijdelijke Postgres-database in Docker (Testcontainers). De regels van de winkelwagen (maximaal 10 stuks, opties, sleutel) en het lezen van een prijs hebben eigen tests met Vitest in `web/src/lib`. Voor T-12 controleert `npm run validate:html` de HTML van alle pagina's per rol, met vaste voorbeeldgegevens in plaats van de API. De gevulde winkelwagen, het optievenster en foutmeldingen na een formulier vallen daarbuiten, want die ontstaan pas in de browser of na het versturen. De CSS wordt met de hand gecontroleerd. Alles behalve dat laatste draait bij elke pull request in CI.

---

## 4. Functioneel ontwerp

### 4.1 Usecasediagram

Links de actoren, in het kader het systeem met de usecases. Een beheerder is ook een medewerker (generalisatie): een beheerder kan alles wat een medewerker kan. *Controle 18+* en *Voorraad afboeken* zijn met «include» aan het bestellen gekoppeld, omdat ze bij iedere bestelling verplicht meelopen.

![Usecasediagram](diagrams/use-cases.png)

Bron: [`diagrams/use-cases.puml`](diagrams/use-cases.puml)

### 4.2 Usecasebeschrijving UC-03: Bestelling plaatsen

| Onderdeel | Beschrijving |
|---|---|
| **Naam** | UC-03 Bestelling plaatsen |
| **Actor** | Gast (primair). Medewerker via UC-07, met hetzelfde verloop. |
| **Doel** | De gast bestelt één of meer producten die bij de bar of keuken binnenkomen. |
| **Precondities** | De gast is ingelogd (UC-01). Er loopt een event. |
| **Postcondities (succes)** | Er is een bestelling met status *Nieuw* in het lopende event, met per regel de productnaam, gekozen opties en prijs op dat moment. De voorraad van de gebruikte voorraaditems is verlaagd (niet onder 0). |
| **Postcondities (fout)** | Er is niets opgeslagen en de voorraad is ongewijzigd. |
| **Trigger** | De gast tikt op "Bestellen" in de winkelwagen. |

**Hoofdscenario**

1. De gast opent het menu. Het systeem toont de zichtbare producten per categorie met prijs, een 18+-label waar dat geldt en het label "Op" als er te weinig voorraad is voor één portie.
2. De gast tikt bij een product op "+".
3. Als het product optiegroepen heeft, toont het systeem een venster waarin de gast per groep precies één optie kiest en het aantal instelt.
4. De gast voegt het product toe aan de winkelwagen. Het systeem werkt het aantal items en het totaalbedrag in de winkelwagenbalk bij.
5. De gast herhaalt stap 2 t/m 4 voor andere producten.
6. De gast tikt op "Bestellen".
7. Het systeem kijkt eerst of deze bestelling al is opgeslagen (zelfde sleutel) en controleert daarna:
   a. of er een event loopt;
   b. of de bestelling 1 t/m 10 stuks bevat;
   c. of alle producten bestaan en niet verborgen zijn;
   d. of de gast 18+ is als er 18+-producten in zitten;
   e. of per optiegroep precies één bestaande optie is gekozen.
8. Het systeem boekt per voorraaditem de hoeveelheid af en slaat de bestelling op, samen in één transactie.
9. Het systeem toont een bevestiging met het bestelnummer, en de bestelling staat met het totaalbedrag bij "Mijn bestellingen" met status *Nieuw*.

**Alternatieve scenario's**

| Bij stap | Situatie | Afhandeling |
|---|---|---|
| 7 | De bestelling was al opgeslagen | Het systeem geeft de eerste bestelling terug. Er wordt niets extra opgeslagen of afgeboekt. |
| 7a | Er loopt geen event | Het wachtscherm "Er loopt nu geen event" verschijnt. Niets opgeslagen. |
| 7b | Meer dan 10 stuks | Melding "Maximaal 10 stuks per bestelling". De winkelwagen blijft staan. |
| 7c | Een product is net verborgen of verwijderd | Melding "Een product is niet meer beschikbaar". De gast past de winkelwagen aan. |
| 7d | 18+-product voor een gast zonder 18+ | Melding "Deze bestelling bevat 18+-producten". 18+-producten zijn in het menu al gemarkeerd. |
| 7e | Optie ontbreekt of hoort niet (meer) bij het product | Zelfde melding als bij 7c. De regel krijgt "Niet meer beschikbaar". |
| 6 | Meer dan 5 bestellingen in 10 seconden | Melding "Even rustig aan, probeer het zo opnieuw" (429). |
| 6 | De verbinding valt weg, dus het is onzeker of de bestelling is aangekomen | Melding dat de bestelling misschien al binnen is, met de knop Opnieuw. Opnieuw versturen is veilig, want de sleutel blijft gelijk zolang de winkelwagen niet verandert. |
| 8 | Voorraad is (bijna) op | Bestelling gaat wel door; de voorraad stopt op 0. Bewuste keuze: de telling op een feest is grof, en een gast mag niet geweigerd worden door een telfout. |

**Uitzondering:** de sessie is verlopen. Het systeem geeft 401 en stuurt de gast naar het inlogscherm. De winkelwagen blijft in de browser bewaard.

### 4.3 Overige usecases (kort)

| UC | Actor | Korte beschrijving |
|---|---|---|
| UC-01 | Alle | Inloggen met gebruikersnaam en wachtwoord; na 5 fouten tijdelijk geblokkeerd. Uitloggen wist de sessie-cookie. |
| UC-02 | Alle | Producten per categorie, zonder verborgen producten; die ziet de beheerder alleen bij Producten. Een medewerker ziet het menu nadat er een gast is gekozen (UC-07). |
| UC-04 | Gast | Lijst met eigen bestellingen in het lopende event, nieuwste eerst, met status. |
| UC-05 | Medewerker | Alle bestellingen van het lopende event, gegroepeerd per status. |
| UC-06 | Medewerker | Status een stap verder of een stap terug zetten (*Nieuw*, *In bereiding*, *Geserveerd*), of annuleren zolang de bestelling niet geserveerd is. *Geannuleerd* is definitief. |
| UC-07 | Medewerker | Als UC-03, maar eerst de gast kiezen. De 18+-controle geldt voor de gast, niet voor de medewerker. |
| UC-08 | Beheerder | Product toevoegen, wijzigen, verbergen of verwijderen, inclusief optiegroepen en voorraadverbruik (foto gepland). Een categorie die al bestaat, krijgt de bestaande schrijfwijze. |
| UC-09 | Beheerder | Voorraaditem toevoegen, wijzigen of verwijderen; hoeveelheid corrigeren met reden; mutatielog bekijken. Elke naam komt één keer voor. Een medewerker kan de lijst alleen bekijken. |
| UC-10 | Beheerder | Event starten (voorraad meenemen of op 0 zetten, dat laatste wordt gelogd) en stoppen. Bij het stoppen waarschuwt het systeem voor open bestellingen, want die ziet daarna niemand meer. |
| UC-11 | Beheerder | Gebruiker aanmaken, naam, rol en 18+ wijzigen, nieuw wachtwoord instellen, verwijderen. Een gebruikersnaam bestaat uit letters (ook met accenten), cijfers en - . _ @ +. Een gebruiker met bestellingen kan niet verwijderd worden, en de beheerder kan zichzelf niet wijzigen of verwijderen. |

---

## 5. Interactieontwerp

### 5.1 Welke informatie per scherm

Per scherm staat de informatie in de volgorde waarin ze op het scherm staat, van boven naar beneden. Het belangrijkste staat steeds bovenaan of binnen bereik van de duim.

| Scherm | Rol | Informatie (van boven naar beneden) | Acties |
|---|---|---|---|
| Inloggen | Iedereen | Logo en slogan, foutmelding (als die er is), gebruikersnaam, wachtwoord, uitleg voor wie geen account heeft | Inloggen, wachtwoord tonen |
| Menu | Gast, medewerker | Titel en event, categorieknoppen, per categorie de producten (pictogram van de categorie, naam, beschrijving, prijs, 18+-label, "Op"), winkelwagenbalk | Op categorie filteren, toevoegen, aantal wijzigen, winkelwagen openen |
| Winkelwagen | Gast, medewerker | Regels met opties, prijs en aantal, totaal, teller "x van max. 10 stuks" | Aantal wijzigen, regel verwijderen, bestellen |
| Opties kiezen | Gast, medewerker | Pictogram, naam, prijs, beschrijving, per optiegroep de keuzes met "Op" waar dat geldt, aantal | Optie kiezen, aantal wijzigen, toevoegen |
| Mijn bestellingen | Gast | Bevestiging na bestellen, actieve bestellingen met voortgang, afgeronde bestellingen | (alleen lezen) |
| Account | Iedereen | Gebruikersnaam, rol, 18+, weergave (licht, donker; gepland) | Uitloggen, weergave kiezen (gepland) |
| Geen event | Iedereen | Uitleg dat er nu geen event loopt; het scherm ververst vanzelf | Beheerder: naar Events |
| Niet gevonden | Iedereen | Wat er niet bestaat (pagina, product, voorraaditem of gebruiker) | Naar beginscherm |
| Storing | Iedereen | Uitleg dat Tapp even niet bereikbaar is | Opnieuw proberen |
| Bestellingenbord | Medewerker | Event, per status (Nieuw, In bereiding, Geserveerd) de bestellingen met nummer, gast, bestelde producten en wachttijd | Bestelling openen, bestellen namens gast |
| Bestellingdetail | Medewerker | Nummer, status, gast, tijd, wie de bestelling plaatste, regels met opties en prijs, totaal | Volgende status, vorige status, annuleren |
| Bestellen namens | Medewerker | Gastenlijst met 18+, daarna het menu met de gekozen gast in beeld | Gast zoeken en kiezen, bestellen |
| Voorraad | Medewerker, beheerder | Voorraaditems met eenheid en hoeveelheid, "Bijna op" of "Op"; voor de beheerder ook correctie en mutatielog | Beheerder: toevoegen, wijzigen, verwijderen, corrigeren |
| Producten | Beheerder | Producten met categorie, prijs, 18+ en zichtbaarheid; formulier met velden, voorraadverbruik en optiegroepen (foto gepland) | Toevoegen, wijzigen, verbergen, verwijderen |
| Events | Beheerder | Lopend event of het formulier om er een te starten, eerdere events | Starten (voorraad meenemen of op 0), stoppen |
| Gebruikers | Beheerder | Gebruikers met rol en 18+; formulier van de gekozen gebruiker | Toevoegen, naam, rol en 18+ wijzigen, nieuw wachtwoord instellen, verwijderen |
| Meer | Beheerder (mobiel) | Beheeronderdelen en accountinstellingen | Naar producten, events, gebruikers, account, uitloggen |

"Bijna op" verschijnt als de hoeveelheid op of onder de drempel van het voorraaditem zit. De drempel staat per item in de database, standaard 5. Bij 0 staat er "Op". Op het menu staat "Op" bij een product of optie als de voorraad te laag is voor één portie. Bestellen kan dan nog wel, omdat de telling grof is.

### 5.2 Navigatie

De navigatie hangt af van de rol en van de schermbreedte. Na inloggen komt een gast op het menu (of op het wachtscherm als er geen event loopt), en een medewerker of beheerder op het bestellingenbord.

| | Mobiel: tabbalk onderaan | Desktop: bovenbalk |
|---|---|---|
| Gast | Menu, Bestellingen, Account | Menu, Mijn bestellingen; account via de avatar rechtsboven |
| Medewerker | Bestellingen, Bestellen, Voorraad, Account | Bestellingen, Bestellen, Voorraad; account via de avatar |
| Beheerder | Bestellingen, Bestellen, Voorraad, Meer | Bestellingen, Bestellen, Voorraad, Producten, Events, Gebruikers |

- **Tabbalk op mobiel.** Een tabbalk ligt onder de duim en laat altijd zien waar je bent. De beheerder heeft te veel onderdelen voor één balk, dus de minder gebruikte onderdelen (producten, events, gebruikers) staan onder *Meer*.
- **Actieve plek.** Het actieve onderdeel heeft een lichtgrijs vlak achter het pictogram (mobiel) of de tekst (desktop).
- **Onderliggende schermen** zoals het bestellingdetail en het productformulier openen op mobiel als eigen pagina met een teruglink bovenaan de inhoud. De bovenbalk en de tabbalk blijven staan, zodat de gebruiker vanaf elk scherm direct naar een ander onderdeel kan. Op desktop openen ze naast de lijst, zodat de lijst in beeld blijft.
- **Event in beeld.** Op desktop staat rechtsboven altijd welk event loopt (of "Geen event").
- **Adres van een andere rol.** Wie een pagina opent die niet bij de eigen rol hoort, komt op een pagina die daar wel bij hoort. Een medewerker die `/menu` opent, gaat bijvoorbeeld naar *Bestellen*.

![Navigatie per rol](diagrams/navigation.png)

Bron: [`diagrams/navigation.puml`](diagrams/navigation.puml)

### 5.3 Lay-out en responsive design

- **Mobile first.** De basis-CSS is voor een smal scherm; met `min-width`-mediaqueries komt er ruimte bij.
- **Breekpunten:**

  | Breedte | Lay-out |
  |---|---|
  | < 40rem (640 px) | Eén kolom, tabbalk onderaan, winkelwagenbalk zwevend boven de tabbalk, opties en winkelwagen als venster vanaf onderen, bord met tabs per status |
  | ≥ 40rem | Meer witruimte, productrijen in twee kolommen |
  | ≥ 64rem (1024 px) | Bovenbalk in plaats van tabbalk, winkelwagen als vaste kolom rechts (bij bestellen namens een gast als balk onderaan, omdat links de gastenlijst staat), opties als dialoog, bord in drie kolommen, beheerschermen met tabel links en formulier rechts, bestellingdetail als paneel rechts |

- De inhoud is maximaal 72rem (1152 px) breed en gecentreerd, zodat tabellen en formulieren naast elkaar passen zonder dat regels te lang worden.
- Knoppen en aanraakvlakken zijn minimaal 44 × 44 px. De hoofdknop van een scherm (Bestellen, Toevoegen, Start bereiding) staat onderaan, binnen bereik van de duim.
- De lay-out gebruikt CSS Grid en Flexbox; er zijn geen vaste pixelbreedtes voor kolommen.

### 5.4 Kleurenschema

Wit, zwart en veel witruimte: een wit vlak, zwarte tekst en knoppen, en dunne grijze lijnen. Kleur komt alleen voor bij een status, zodat de aandacht daar vanzelf heen gaat. Licht is de standaard. Het donkere schema is ontworpen, maar nog niet gebouwd (bouwstap 1g): onder Account kan de gebruiker dan kiezen voor donker, en die keuze wordt in de browser bewaard.

| Rol | CSS-variabele | Licht | Donker | Gebruik |
|---|---|---|---|---|
| Achtergrond | `--color-bg` | `#ffffff` | `#0a0a0a` | Pagina-achtergrond |
| Vlak | `--color-surface` | `#ffffff` | `#141414` | Kaarten, balken, formulieren |
| Verdiept vlak | `--color-sunken` | `#f5f5f5` | `#1c1c1c` | Bordkolommen, gesegmenteerde knoppen, alleen-lezen velden |
| Tekst | `--color-text` | `#111111` | `#f5f5f5` | Gewone tekst, logo |
| Gedempte tekst | `--color-muted` | `#666666` | `#a3a3a3` | Beschrijvingen, labels, tijden |
| Rand | `--color-border` | `#e5e5e5` | `#2a2a2a` | Randen en scheidingslijnen |
| Primair | `--color-primary` | `#111111` | `#f5f5f5` | Hoofdknoppen, actieve categorie, winkelwagenbalk |
| Tekst op primair | `--color-on-primary` | `#ffffff` | `#0a0a0a` | Tekst en pictogrammen op primair |
| Actief vlak | `--color-accent-bg` | `#f5f5f5` | `#262626` | Actieve navigatie, gekozen optie, gekozen rij |
| Nieuw | `--color-new-bg` / `--color-new-text` | `#e8f0fe` / `#1d4ed8` | `#172554` / `#93c5fd` | Status *Nieuw* |
| Waarschuwing | `--color-warn-bg` / `--color-warn-text` | `#fdf1d8` / `#8a4b08` | `#3a2a0a` / `#fbbf24` | Status *In bereiding*, lange wachttijd, "Onder 18", "Op" op het menu, waarschuwingen |
| Fout | `--color-danger-bg` / `--color-danger` | `#fdecea` / `#b42318` | `#3a1414` / `#f87171` | Foutmeldingen, *Geannuleerd*, "Bijna op" en "Op" bij de voorraad, verwijderen |
| Goed | `--color-ok` | `#15803d` | `#4ade80` | Stip bij lopend event en nieuwe bestelling, vinkje in meldingen |
| Neutraal | `--color-neutral-bg` / `--color-neutral-text` | `#f0f0f0` / `#525252` | `#262626` / `#b5b5b5` | Status *Geserveerd*, labels zoals 18+ |

**Contrast.** Alle tekstcombinaties halen WCAG 2.1 AA (≥ 4,5 : 1):

| Combinatie | Licht | Donker |
|---|---|---|
| Tekst op achtergrond | 18,9 : 1 | 18,2 : 1 |
| Gedempte tekst op achtergrond | 5,7 : 1 | 7,8 : 1 |
| Tekst op primaire knop | 18,9 : 1 | 18,2 : 1 |
| Nieuw | 5,8 : 1 | 8,1 : 1 |
| Waarschuwing | 6,1 : 1 | 8,3 : 1 |
| Fout op foutvlak | 5,7 : 1 | 5,9 : 1 |
| Neutraal label | 6,9 : 1 | 7,4 : 1 |

**Status altijd met tekst.** Een status heeft een eigen kleur, maar staat er ook altijd als woord bij. Zo werkt het ook voor kleurenblinde gebruikers:

| Status | Kleur | Waarom |
|---|---|---|
| Nieuw | Blauw | Vraagt aandacht van de bar |
| In bereiding | Waarschuwing (amber) | Is bezig, nog niet klaar |
| Geserveerd | Neutraal (grijs) | Afgerond, geen actie meer |
| Geannuleerd | Fout (rood) | Gaat niet door |

De variabelen staan in [web/src/app.css](../web/src/app.css), zodat het schema op één plek te wijzigen is. De donkere waarden komen daar bij bouwstap 1g bij, onder `[data-theme="dark"]`.

### 5.5 Lettertypes en -groottes

- **Lettertype:** de schreefloze systeemletter van het apparaat (`Inter, system-ui, -apple-system, 'Segoe UI', Roboto, sans-serif`). [Inter](https://rsms.me/inter/) staat vooraan en wordt alleen gebruikt als hij op het apparaat is geïnstalleerd. De app downloadt geen lettertype, zodat de pagina direct in de juiste letter staat en er niets verspringt.
- **Groottes** (in `rem`, zodat de lettergrootte van de browser wordt gerespecteerd):

  | Element | Variabele | Grootte | Gewicht |
  |---|---|---|---|
  | Paginatitel `h1` en bestelnummer in het detail, desktop | `--size-h1` | 2rem (32 px) | 700 |
  | Paginatitel `h1` en bestelnummer in het detail, mobiel | `--size-h1` | 1,75rem (28 px) | 700 |
  | Naam in dialoog | `--size-h2` | 1,375rem (22 px) | 700 |
  | Categorie, bestelnummer op een kaart | `--size-h3` | 1,125rem (18 px) | 700 |
  | Gewone tekst, invoervelden, productnaam, sectietitel in een paneel ("Correctie") | `--size-body` | 1rem (16 px) | 400, namen en titels 600 of 700 |
  | Knoppen | `--size-button` | 0,9375rem (15 px) | 600 |
  | Kleine tekst (tijd, prijs) | `--size-small` | 0,875rem (14 px) | 400 of 600 |
  | Labels boven velden, sectielabels, beschrijving van een product | `--size-label` | 0,8125rem (13 px) | 600 of 700 |
  | Statuslabels | `--size-caption` | 0,75rem (12 px) | 600 |
  | Tekst in de tabbalk | `--size-tab` | 0,6875rem (11 px) | 500, actief 600 |

- Regelhoogte 1,5 voor lopende tekst. Invoervelden zijn minimaal 16 px, zodat iOS niet inzoomt bij het typen.
- Er zijn maar vier gewichten. Het verschil tussen titel, naam en toelichting zit vooral in gewicht en kleur, niet in veel verschillende groottes. Dat houdt het strak.

### 5.6 Wireframes

De wireframes zijn high-fidelity: ze gebruiken de echte kleuren, lettergroottes, pictogrammen en voorbeeldteksten uit 5.4 en 5.5. De productfoto's zijn vlakken met een pictogram; in de app staat daar het pictogram dat bij de naam van de categorie past (bier, wijn, koffie, snacks, anders een glas). Elk scherm is uitgewerkt voor mobiel (360 px breed) en desktop (1280 px breed). Alle schermen zijn in de lichte modus getekend, en drie sleutelschermen ook in de donkere modus. De onderdelen die nog gepland zijn (weergave kiezen, foto wijzigen) staan er al in. De lijsten en formulieren van producten en voorraad zijn vereenvoudigd getekend; de tekst eronder beschrijft wat er in de app staat.

De SVG's worden gemaakt met [`wireframes/genereer.py`](wireframes/genereer.py). Alle schermen gebruiken daarin dezelfde onderdelen (tabbalk, knoppen, productrij, statuslabel), zodat ze overal gelijk zijn. Na een wijziging: `python3 docs/wireframes/genereer.py`.

#### Inloggen

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/01-inloggen-mobiel.svg" width="220" alt="Inloggen, mobiel"> | <img src="wireframes/01-inloggen-desktop.svg" width="560" alt="Inloggen, desktop"> |

Mobiel toont de foutmelding na een verkeerd wachtwoord: een melding bovenaan en een rode rand om het veld. Op desktop staat hetzelfde formulier gecentreerd op een wit vlak. Onder het logo staat de slogan, verder is er geen afbeelding.

#### Menu en winkelwagen (gast)

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/02-menu-mobiel.svg" width="220" alt="Menu, mobiel"> | <img src="wireframes/02-menu-desktop.svg" width="560" alt="Menu, desktop"> |
| <img src="wireframes/03-winkelwagen-mobiel.svg" width="220" alt="Winkelwagen, mobiel"> | <img src="wireframes/03-winkelwagen-desktop.svg" width="560" alt="Winkelwagen met fout, desktop"> |

Alle categorieën staan onder elkaar met een kop. De categorieknoppen blijven bovenaan staan: "Alles" toont alles, een categorie toont alleen die categorie. Een product zonder opties gaat met één tik op + in de winkelwagen, en de + wordt dan een teller (− 2 +). Op mobiel zweeft de winkelwagenbalk boven de tabbalk zodra er iets in zit. Bij 10 stuks staat boven de balk "Maximaal 10 stuks per bestelling." Een tik op de balk opent de winkelwagen als venster vanaf onderen. Op desktop staat de winkelwagen altijd rechts. Het tweede desktopscherm toont de melding als een product net verborgen is.

#### Opties kiezen

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/04-opties-mobiel.svg" width="220" alt="Opties, mobiel"> | <img src="wireframes/04-opties-desktop.svg" width="560" alt="Opties, desktop"> |

Per optiegroep staat "Kies 1", en elke optie is een grote tegel. De gekozen tegel heeft een vinkje, een zwarte rand en een grijs vlak. Een optie waarvan de voorraad op is, krijgt het label "Op" en blijft te kiezen. De knop onderaan toont direct het bedrag. Opties hebben geen meerprijs, want het datamodel kent die niet.

#### Mijn bestellingen

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/05-mijn-bestellingen-mobiel.svg" width="220" alt="Mijn bestellingen, mobiel"> | <img src="wireframes/05-mijn-bestellingen-desktop.svg" width="560" alt="Mijn bestellingen, desktop"> |

Na het bestellen komt de gast hier, met bovenaan de melding "Bestelling #14 geplaatst". Actieve bestellingen hebben een voortgangsbalk Nieuw → In bereiding → Geserveerd, zodat de gast in één oogopslag ziet hoe ver de bestelling is. Afgeronde bestellingen staan compact eronder.

#### Account en weergave

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/06-account-mobiel.svg" width="220" alt="Account, mobiel"> | <img src="wireframes/06-account-desktop.svg" width="560" alt="Account, desktop"> |

Hier ziet de gebruiker de eigen gegevens en logt uit. De keuze tussen licht en donker is gepland (bouwstap 1g). Op desktop opent dit scherm via de avatar rechtsboven.

#### Geen event

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/07-geen-event-mobiel.svg" width="220" alt="Geen event, mobiel"> | <img src="wireframes/07-geen-event-desktop.svg" width="560" alt="Geen event, desktop"> |

Als er geen event loopt, ziet de gast geen menu maar een wachtscherm. Dat voorkomt dat de gast een hele bestelling samenstelt en pas bij "Bestellen" een foutmelding krijgt. Het scherm ververst elke 15 seconden, dus zodra het event start verschijnt het menu. Medewerkers zien hetzelfde scherm bij Bestellingen en Bestellen, en de beheerder krijgt er de knop "Naar Events" bij.

#### Bestellingenbord en detail (medewerker)

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/08-bord-mobiel.svg" width="220" alt="Bord, mobiel"> | <img src="wireframes/08-bord-desktop.svg" width="560" alt="Bord, desktop"> |
| <img src="wireframes/09-bestelling-detail-mobiel.svg" width="220" alt="Detail, mobiel"> | <img src="wireframes/09-bestelling-detail-desktop.svg" width="560" alt="Detail, desktop"> |

Een kaart op het bord toont nummer, gast, de bestelde producten en de wachttijd. Zo kan de bar aan de slag zonder elke bestelling te openen. Na 10 minuten kleurt de wachttijd amber. Een stip markeert een bestelling die net binnenkwam. Het bord ververst elke 10 seconden vanzelf. Op desktop staan drie kolommen naast elkaar en op mobiel tabs met een teller. Een tik op een kaart opent het detail met de regels, het totaal en wie de bestelling plaatste. Daar zet de medewerker de bestelling een stap verder of terug, of annuleert hem (na bevestiging).

#### Bestellen namens een gast

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/10-bestellen-namens-mobiel.svg" width="220" alt="Bestellen namens, mobiel"> | <img src="wireframes/10-bestellen-namens-desktop.svg" width="560" alt="Bestellen namens, desktop"> |

Eerst kiest de medewerker de gast. Bij elke gast staat of die 18+ is, omdat de 18+-controle voor de gast geldt. Daarna verschijnt hetzelfde menu, met een balk die steeds laat zien voor wie er besteld wordt. Kiest de medewerker een andere gast terwijl er nog iets in de wagen zit, dan vraagt de app eerst of die wagen leeg mag.

#### Voorraad

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/11-voorraad-mobiel.svg" width="220" alt="Voorraad, mobiel"> | <img src="wireframes/11-voorraad-desktop.svg" width="560" alt="Voorraad, desktop"> |

Een medewerker ziet dezelfde lijst, maar zonder de knop Nieuw en zonder correctie. De beheerder ziet op desktop naast de tabel het gekozen item, het correctieformulier (aantal plus reden), de mutatielog en het formulier om het item te wijzigen. De melding "Voorraaditem opgeslagen" staat bovenaan, boven de correctie, zodat die ook op een telefoon meteen in beeld is.

#### Producten

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/12-producten-mobiel.svg" width="220" alt="Producten, mobiel"> | <img src="wireframes/12-producten-desktop.svg" width="560" alt="Producten, desktop"> |
| <img src="wireframes/13-product-formulier-mobiel.svg" width="220" alt="Productformulier, mobiel"> | Op desktop staat het formulier rechts naast de tabel (zie hierboven). |

Verborgen producten zijn gedempt en hebben het label "Verborgen". Het formulier bevat de gewone velden, schakelaars voor 18+ en verborgen, het voorraadverbruik en de optiegroepen. De foto is gepland (bouwstap 7c). Voorraad, events en gebruikers hebben dezelfde opbouw (lijst plus formulier), zodat de beheerder maar één patroon hoeft te leren.

#### Events

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/14-events-mobiel.svg" width="220" alt="Events, mobiel"> | <img src="wireframes/14-events-desktop.svg" width="560" alt="Events, desktop"> |

Mobiel toont de situatie met een lopend event en de knop "Event stoppen". Desktop toont de situatie zonder event: een waarschuwing en het formulier om een event te starten, met de keuze tussen de voorraad meenemen en de voorraad op 0 zetten. "Event stoppen" vraagt eerst om bevestiging. Staan er nog open bestellingen, dan noemt de vraag het actuele aantal en waarschuwt dat gasten en personeel die daarna niet meer zien.

#### Gebruikers en Meer

| Mobiel | Desktop |
|---|---|
| <img src="wireframes/15-gebruikers-mobiel.svg" width="220" alt="Gebruikers, mobiel"> | <img src="wireframes/15-gebruikers-desktop.svg" width="560" alt="Gebruikers, desktop"> |
| <img src="wireframes/16-meer-mobiel.svg" width="220" alt="Meer, mobiel"> | Op desktop staan deze onderdelen direct in de bovenbalk. |

De beheerder kan de gebruikersnaam van een ander account wijzigen; die gebruiker logt daarna in met de nieuwe naam. Onder het formulier staat een apart blok om een nieuw wachtwoord in te stellen (niet getekend). Bij een gebruiker met bestellingen staat onder de verwijderknop waarom verwijderen niet kan. *Meer* bestaat alleen op mobiel en bevat de beheeronderdelen die niet in de tabbalk passen.

#### Donkere modus

| Menu (gast onder 18) | Mijn bestellingen | Bord met lege kolom |
|---|---|---|
| <img src="wireframes/02-menu-mobiel-donker.svg" width="200" alt="Menu donker"> | <img src="wireframes/05-mijn-bestellingen-mobiel-donker.svg" width="200" alt="Mijn bestellingen donker"> | <img src="wireframes/08-bord-desktop-donker.svg" width="420" alt="Bord donker"> |

Het donkere menu laat ook zien wat een gast onder 18 ziet. De 18+-producten staan er wel, maar zonder +, met de tekst "Alleen 18+". Zo weet de gast waarom ze niet te bestellen zijn. Het donkere bord toont de lege staat van de kolom Nieuw.

### 5.7 Het bestelproces stap voor stap

1. **Menu.** De gast scrolt door de categorieën of filtert met een categorieknop.
2. **Toevoegen.** Bij een product zonder opties tikt de gast op +. Het product gaat direct in de wagen en de + wordt een teller. Bij een product met opties opent het optievenster (stap 3).
3. **Opties.** De gast kiest per groep één optie, stelt het aantal in en tikt op "Toevoegen · € …". Het venster sluit.
4. **Winkelwagen.** De winkelwagenbalk toont het aantal en het totaal. Een tik opent de winkelwagen, waar de gast aantallen aanpast of regels weghaalt. De teller "x van max. 10 stuks" waarschuwt vóór de grens.
5. **Bestellen.** De gast tikt op "Bestellen · € …". De knop toont een laadstatus en is tijdens het versturen niet nog eens aan te tikken. De app stuurt een sleutel mee die pas verandert als de winkelwagen verandert, zodat opnieuw versturen nooit een dubbele bestelling geeft.
6. **Bevestiging.** De gast gaat naar *Mijn bestellingen* met de melding "Bestelling #14 geplaatst". De nieuwe bestelling staat bovenaan met status *Nieuw*, en de winkelwagen is leeg.
7. **Volgen.** De voortgangsbalk werkt vanzelf bij als de bar de status wijzigt.

Gaat er bij stap 5 iets mis, dan blijft de gast in de winkelwagen en blijft de inhoud staan (zie 5.8).

### 5.8 Foutmeldingen en lege staten

Een melding zegt wat er aan de hand is en wat de gebruiker kan doen, in gewone taal en zonder foutcodes. Foutmeldingen staan bij de plek waar het probleem zit: bij het veld, of bovenaan de winkelwagen. Na een mislukt formulier (inloggen en beheer) springt de cursor naar het eerste foute veld.

| Situatie | Waar | Melding |
|---|---|---|
| Verkeerd wachtwoord | Inloggen, bovenaan en bij het veld | "Gebruikersnaam of wachtwoord klopt niet. Probeer het opnieuw." |
| Te vaak fout ingelogd | Inloggen | "Te veel pogingen. Probeer het over een paar minuten opnieuw." |
| Leeg veld bij inloggen | Inloggen, bij het veld | "Vul je gebruikersnaam in." of "Vul je wachtwoord in." |
| Sessie verlopen | Elk scherm → inloggen | "Je bent uitgelogd. Log opnieuw in." De winkelwagen blijft bewaard. |
| API niet bereikbaar | Elk scherm wordt storingspagina | "Tapp is even niet bereikbaar" met de knop Opnieuw proberen. De gebruiker blijft ingelogd. |
| Onbekend adres of verwijderd item | Pagina "Niet gevonden" | "Deze pagina bestaat niet." of bijvoorbeeld "Dit product bestaat niet.", met de knop Naar beginscherm |
| Geen event | Menu wordt wachtscherm | "Er loopt nu geen event" |
| Meer dan 10 stuks | Boven de winkelwagenbalk | "Maximaal 10 stuks per bestelling." De + wordt bij 10 uitgeschakeld. |
| Product niet meer beschikbaar | Winkelwagen, bovenaan en bij de regel | "Een product is niet meer beschikbaar. Pas je wagen aan." De regel krijgt "Niet meer beschikbaar" en de knop Verwijderen. |
| 18+-product | Menu | Geen +, maar "Alleen 18+" bij het product |
| 18+-product toch besteld | Winkelwagen | "Deze bestelling bevat 18+-producten." |
| Te snel achter elkaar | Winkelwagen | "Even rustig aan, probeer het zo opnieuw." |
| Geen verbinding bij bestellen | Winkelwagen, onder de knop | "Geen verbinding. De bestelling is misschien al binnen. Opnieuw proberen is veilig." met de knop Opnieuw |
| Winkelwagen gewijzigd na een weggevallen verbinding | Winkelwagen, onder de knop | "Geen verbinding. De vorige bestelling is misschien al binnen. Kijk eerst bij de bestellingen." |
| Verversen mislukt | Bord en Mijn bestellingen | "Verversen lukt nu niet. We proberen het zo opnieuw." De laatste lijst blijft staan. |
| Status al gewijzigd door een ander | Bestellingdetail | "Deze stap kan niet meer. De status is al aangepast." |
| Gekozen gast is verwijderd | Bestellen namens | "Deze gast bestaat niet meer." |
| Gebruiker met bestellingen verwijderen | Gebruikersformulier | "Kan niet: … heeft al bestellingen geplaatst." |
| Verplicht veld leeg | Beheerformulieren, bij het veld | Bijvoorbeeld "Vul een naam in.", "Vul een prijs in." of "Vul een gebruikersnaam in." |
| Naam bestaat al | Gebruiker en voorraaditem, bij het veld | "Deze naam is al in gebruik." |
| Verkeerd teken in een gebruikersnaam | Gebruikersformulier, bij het veld | "Gebruik alleen letters, cijfers en - . _ @ +" |
| Wachtwoord te kort | Gebruikersformulier, bij het veld | "Het wachtwoord moet minimaal 6 tekens hebben." |
| Prijs te hoog | Productformulier, bij het veld | "Maximaal € 1000." |
| Correctie onder 0 | Voorraad, bij het veld | "De voorraad kan niet onder 0." |
| Voorraaditem in gebruik verwijderen | Voorraad | "Kan niet: dit item wordt gebruikt door een product." |

| Lege staat | Weergave |
|---|---|
| Geen bestellingen in een kolom van het bord | "Geen nieuwe bestellingen. Nieuwe bestellingen verschijnen hier vanzelf.", "Niets in bereiding." of "Nog niets geserveerd." |
| Nog geen eigen bestellingen | "Nog niets besteld. Kies iets uit het menu." met de knop Naar menu |
| Winkelwagen leeg | De winkelwagenbalk is niet zichtbaar; op desktop staat er "Je winkelwagen is leeg." |
| Nog geen producten of voorraaditems | "Nog geen producten." of "Nog geen voorraaditems." |
| Nog geen eerdere events | "Nog geen eerdere events." |
| Nog geen gasten bij Bestellen | "Er zijn nog geen gasten. Een beheerder maakt ze aan bij Gebruikers." |
| Leeg menu | "Er staat nog niets op het menu" |
| Zoeken zonder resultaat | "Geen resultaten voor '…'" |

Na een geslaagde actie in beheer (opslaan, correctie, wachtwoord ingesteld, event gestart of gestopt) verschijnt een korte melding in dezelfde stijl als "Bestelling #14 geplaatst".

---

## 6. Databaseontwerp

Het ontwerp volgt drie stappen: eerst een conceptueel ERD zonder technische details, daarna het relationele schema waarin alle relaties met vreemde sleutels zijn opgelost, en tot slot de DDL met datatypes.

### 6.1 Conceptueel ERD

Alleen entiteiten, relaties en kardinaliteiten. Nog geen vreemde sleutels, datatypes of koppeltabellen.

![Conceptueel ERD](diagrams/erd-conceptual.png)

Bron: [`diagrams/erd-conceptual.puml`](diagrams/erd-conceptual.puml)

**Attributen per entiteit**

| Entiteit | Attributen (sleutel onderstreept) |
|---|---|
| Gebruiker | <u>gebruikersnaam</u>, wachtwoord, is18plus |
| Rol | <u>naam</u> (admin, medewerker, gast) |
| Event | <u>naam + starttijd</u>, eindtijd (leeg zolang het event loopt) |
| Bestelling | <u>nummer</u>, status, aangemaakt op |
| Bestelregel | productnaam, opties, stukprijs, aantal |
| Product | <u>naam</u>, omschrijving, foto (gepland), categorie, prijs, is18plus, verborgen |
| Optiegroep | naam |
| Optie | naam |
| Voorraaditem | <u>naam</u>, eenheid, hoeveelheid, drempel |
| Voorraadmutatie | verschil, reden, gebruiker, tijdstip |

De relaties *verbruikt* en *verbruikt extra* hebben zelf een attribuut: **hoeveelheid** (hoeveel van het voorraaditem één stuk verbruikt).

### 6.2 Relationeel schema

Alle relaties zijn nu opgelost met vreemde sleutels. De drie veel-op-veel-relaties worden koppeltabellen. Notatie: **PK** onderstreept, *FK* cursief met de tabel waarnaar hij verwijst.

- **AspNetUsers** (<u>Id</u>, UserName, PasswordHash, Is18Plus, …)
- **AspNetRoles** (<u>Id</u>, Name)
- **AspNetUserRoles** (<u>*UserId* → AspNetUsers, *RoleId* → AspNetRoles</u>)
- **Events** (<u>Id</u>, Name, StartedAt, EndedAt)
- **Orders** (<u>Id</u>, *EventId* → Events, *GuestId* → AspNetUsers, *PlacedById* → AspNetUsers, Status, CreatedAt, Key)
- **OrderLines** (<u>Id</u>, *OrderId* → Orders, ProductId, ProductName, OptionsText, UnitPriceCents, Quantity)
- **Products** (<u>Id</u>, Name, Description, Category, PriceCents, Is18Plus, IsHidden)
- **OptionGroups** (<u>Id</u>, *ProductId* → Products, Name)
- **Options** (<u>Id</u>, *OptionGroupId* → OptionGroups, Name)
- **StockItems** (<u>Id</u>, Name, Unit, Quantity, LowAt)
- **ProductStockAmounts** (<u>*ProductId* → Products, Id</u>, *StockItemId* → StockItems, Amount)
- **OptionStockAmounts** (<u>*OptionId* → Options, Id</u>, *StockItemId* → StockItems, Amount)
- **StockLogs** (<u>Id</u>, *StockItemId* → StockItems, Delta, Reason, User, At)

![Relationeel schema](diagrams/relational-schema.png)

Bron: [`diagrams/relational-schema.puml`](diagrams/relational-schema.puml)

**Bewuste ontwerpkeuzes**

- `OrderLines.ProductId` heeft **geen** vreemde sleutel. Een bestelregel is een momentopname: naam, opties en prijs worden gekopieerd. Zo kan een product later worden gewijzigd of verwijderd zonder dat oude bestellingen veranderen of de verwijdering blokkeren. In het conceptuele ERD staat de relatie *wordt besteld in* wel, omdat die inhoudelijk bestaat.
- `Orders` → `AspNetUsers` en `Orders` → `Events` gebruiken `ON DELETE RESTRICT`: een gast of event met bestellingen kan niet verwijderd worden, zodat de historie compleet blijft.
- `ProductStockAmounts` en `OptionStockAmounts` → `StockItems` gebruiken `RESTRICT`: een voorraaditem dat nog in gebruik is, kan niet weg. Van de kant van het product is het `CASCADE`: verwijder je een product, dan verdwijnen de koppelingen mee.
- Een event loopt zolang `EndedAt` leeg is. Een gefilterde unieke index (`WHERE "EndedAt" IS NULL`) zorgt ervoor dat er maximaal één event tegelijk loopt, ook als twee beheerders tegelijk op "Start" drukken.
- `Orders.Key` is een willekeurige sleutel (uuid) die de app bij een bestelling meestuurt. De unieke index op `PlacedById` en `Key` zorgt ervoor dat een bestelling die twee keer aankomt maar één keer wordt opgeslagen, ook als beide verzoeken tegelijk binnenkomen. Zonder sleutel (`NULL`) geldt die controle niet.
- De naam van een voorraaditem is uniek zonder op hoofdletters te letten. De API controleert dat, de database niet.

### 6.3 Veel-op-veel-relaties

Het ontwerp bevat drie veel-op-veel-relaties:

| Relatie | Koppeltabel | Extra attribuut | Betekenis |
|---|---|---|---|
| Product ↔ Voorraaditem | `ProductStockAmounts` | `Amount` | Een product verbruikt meerdere voorraaditems (een cocktail: rum, cola, limoen) en een voorraaditem wordt door meerdere producten gebruikt (cola in "Cola" en in "Rum-cola") |
| Optie ↔ Voorraaditem | `OptionStockAmounts` | `Amount` | Een optie verbruikt extra voorraad bovenop het product (keuze "Zero" verbruikt een fles cola zero) |
| Gebruiker ↔ Rol | `AspNetUserRoles` | geen | Standaard uit ASP.NET Core Identity; Tapp geeft iedere gebruiker één rol, maar het model laat meer toe |

`ProductStockAmounts` is de belangrijkste: daarmee rekent het systeem bij iedere bestelling uit hoeveel voorraad er af moet.

### 6.4 DDL (SQL CREATE TABLE)

De database is PostgreSQL. De statements komen uit het script dat Entity Framework Core met de Npgsql-provider uit het model genereert (`dotnet ef dbcontext script`), zodat ze overeenkomen met de code. Gewone indexen op vreemde sleutels zijn weggelaten.

Opmerkingen bij de datatypes:

- Een sleutel is `integer` met `GENERATED BY DEFAULT AS IDENTITY` (de database telt zelf op), een `bool` wordt `boolean` en een datum `timestamp with time zone` (altijd opgeslagen in UTC).
- Kolommen met een ontworpen maximale lengte zijn `character varying(n)`; de database weigert dan langere tekst. De API controleert de lengtes ook zelf, zodat de gebruiker een nette melding krijgt. Alleen de lengte van een gebruikersnaam wordt nu enkel door het formulier begrensd.
- Bedragen staan in centen (`integer`), zodat er nooit afrondingsfouten zijn.

```sql
-- Gebruikers en rollen (ASP.NET Core Identity, alleen de gebruikte tabellen)
CREATE TABLE "AspNetRoles" (
    "Id" text NOT NULL,
    "Name" character varying(256),
    "NormalizedName" character varying(256),
    "ConcurrencyStamp" text,
    CONSTRAINT "PK_AspNetRoles" PRIMARY KEY ("Id")
);

CREATE TABLE "AspNetUsers" (
    "Id" text NOT NULL,
    "Is18Plus" boolean NOT NULL,
    "UserName" character varying(256),
    "NormalizedUserName" character varying(256),
    "Email" character varying(256),
    "NormalizedEmail" character varying(256),
    "EmailConfirmed" boolean NOT NULL,
    "PasswordHash" text,
    "SecurityStamp" text,
    "ConcurrencyStamp" text,
    "PhoneNumber" text,
    "PhoneNumberConfirmed" boolean NOT NULL,
    "TwoFactorEnabled" boolean NOT NULL,
    "LockoutEnd" timestamp with time zone,
    "LockoutEnabled" boolean NOT NULL,
    "AccessFailedCount" integer NOT NULL,
    CONSTRAINT "PK_AspNetUsers" PRIMARY KEY ("Id")
);

CREATE TABLE "AspNetUserRoles" (
    "UserId" text NOT NULL,
    "RoleId" text NOT NULL,
    CONSTRAINT "PK_AspNetUserRoles" PRIMARY KEY ("UserId", "RoleId"),
    CONSTRAINT "FK_AspNetUserRoles_AspNetRoles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_AspNetUserRoles_AspNetUsers_UserId" FOREIGN KEY ("UserId") REFERENCES "AspNetUsers" ("Id") ON DELETE CASCADE
);

-- Events en bestellingen
CREATE TABLE "Events" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "Name" character varying(100) NOT NULL,
    "StartedAt" timestamp with time zone NOT NULL,
    "EndedAt" timestamp with time zone,
    CONSTRAINT "PK_Events" PRIMARY KEY ("Id")
);

CREATE TABLE "Orders" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "EventId" integer NOT NULL,
    "GuestId" character varying(450) NOT NULL,
    "PlacedById" character varying(450) NOT NULL,
    "Status" character varying(20) NOT NULL,
    "CreatedAt" timestamp with time zone NOT NULL,
    "Key" uuid,
    CONSTRAINT "PK_Orders" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Orders_AspNetUsers_GuestId" FOREIGN KEY ("GuestId") REFERENCES "AspNetUsers" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Orders_AspNetUsers_PlacedById" FOREIGN KEY ("PlacedById") REFERENCES "AspNetUsers" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Orders_Events_EventId" FOREIGN KEY ("EventId") REFERENCES "Events" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "OrderLines" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "OrderId" integer NOT NULL,
    "ProductId" integer NOT NULL,
    "ProductName" character varying(100) NOT NULL,
    "OptionsText" text NOT NULL,
    "UnitPriceCents" integer NOT NULL,
    "Quantity" integer NOT NULL,
    CONSTRAINT "PK_OrderLines" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_OrderLines_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Orders" ("Id") ON DELETE CASCADE
);

-- Catalogus
CREATE TABLE "Products" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "Name" character varying(100) NOT NULL,
    "Description" character varying(500) NOT NULL,
    "Category" character varying(50) NOT NULL,
    "PriceCents" integer NOT NULL,
    "Is18Plus" boolean NOT NULL,
    "IsHidden" boolean NOT NULL,
    CONSTRAINT "PK_Products" PRIMARY KEY ("Id")
);

CREATE TABLE "OptionGroups" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "ProductId" integer NOT NULL,
    "Name" character varying(50) NOT NULL,
    CONSTRAINT "PK_OptionGroups" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_OptionGroups_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE CASCADE
);

CREATE TABLE "Options" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "OptionGroupId" integer NOT NULL,
    "Name" character varying(50) NOT NULL,
    CONSTRAINT "PK_Options" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_Options_OptionGroups_OptionGroupId" FOREIGN KEY ("OptionGroupId") REFERENCES "OptionGroups" ("Id") ON DELETE CASCADE
);

-- Voorraad
CREATE TABLE "StockItems" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "Name" character varying(100) NOT NULL,
    "Unit" character varying(50) NOT NULL,
    "Quantity" integer NOT NULL,
    "LowAt" integer NOT NULL,
    CONSTRAINT "PK_StockItems" PRIMARY KEY ("Id")
);

-- Koppeltabel veel-op-veel: Product <-> StockItem
CREATE TABLE "ProductStockAmounts" (
    "ProductId" integer NOT NULL,
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "StockItemId" integer NOT NULL,
    "Amount" integer NOT NULL,
    CONSTRAINT "PK_ProductStockAmounts" PRIMARY KEY ("ProductId", "Id"),
    CONSTRAINT "FK_ProductStockAmounts_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES "Products" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_ProductStockAmounts_StockItems_StockItemId" FOREIGN KEY ("StockItemId") REFERENCES "StockItems" ("Id") ON DELETE RESTRICT
);

-- Koppeltabel veel-op-veel: Option <-> StockItem
CREATE TABLE "OptionStockAmounts" (
    "OptionId" integer NOT NULL,
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "StockItemId" integer NOT NULL,
    "Amount" integer NOT NULL,
    CONSTRAINT "PK_OptionStockAmounts" PRIMARY KEY ("OptionId", "Id"),
    CONSTRAINT "FK_OptionStockAmounts_Options_OptionId" FOREIGN KEY ("OptionId") REFERENCES "Options" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_OptionStockAmounts_StockItems_StockItemId" FOREIGN KEY ("StockItemId") REFERENCES "StockItems" ("Id") ON DELETE RESTRICT
);

CREATE TABLE "StockLogs" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "StockItemId" integer NOT NULL,
    "Delta" integer NOT NULL,
    "Reason" character varying(200) NOT NULL,
    "User" character varying(256) NOT NULL,
    "At" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_StockLogs" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_StockLogs_StockItems_StockItemId" FOREIGN KEY ("StockItemId") REFERENCES "StockItems" ("Id") ON DELETE CASCADE
);

-- Maximaal één lopend event
CREATE UNIQUE INDEX "IX_Events_Running" ON "Events" ("EndedAt") NULLS NOT DISTINCT WHERE "EndedAt" IS NULL;

-- Een bestelling met dezelfde sleutel wordt per gebruiker maar één keer opgeslagen
CREATE UNIQUE INDEX "IX_Orders_PlacedById_Key" ON "Orders" ("PlacedById", "Key");

-- Elke gebruikersnaam komt één keer voor, hoofdletters tellen niet mee
CREATE UNIQUE INDEX "UserNameIndex" ON "AspNetUsers" ("NormalizedUserName");
```

Identity maakt ook nog `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserTokens` en `AspNetRoleClaims` aan. Tapp gebruikt die niet; ze staan wel in de migraties in `api/Tapp.Api/Data/Migrations`.

**Logische datatypes en lengtes**

| Kolom | Logisch type | Lengte / bereik |
|---|---|---|
| `UserName` | tekst | 1 t/m 256 tekens: letters (ook met accenten), cijfers en `- . _ @ +` |
| `Products.Name`, `StockItems.Name`, `Events.Name` | tekst | 1 t/m 100 tekens |
| `Products.Category`, `StockItems.Unit`, `OptionGroups.Name`, `Options.Name` | tekst | 1 t/m 50 tekens |
| `StockLogs.Reason` | tekst | 1 t/m 200 tekens |
| `Products.Description` | tekst | max. 500 tekens |
| `PriceCents`, `UnitPriceCents` | geheel getal | 0 t/m 100 000 (€ 1000) |
| `StockItems.Quantity`, `LowAt` | geheel getal | ≥ 0 |
| `Amount` | geheel getal | 1 t/m 1 000 000 |
| `OrderLines.Quantity` | geheel getal | 1 t/m 10 |
| `Orders.Key` | uuid | willekeurig, mag leeg zijn |
| `Orders.Status` | tekst (enum) | `New`, `Preparing`, `Served`, `Cancelled` |
| Datum/tijd | ISO 8601, UTC | `2026-11-27T21:05:00Z` |

---

## 7. Technisch ontwerp (UML)

### 7.1 Gelaagd klassendiagram

Tapp gebruikt een variant van **MVC** die past bij een API met een losse frontend:

| Laag | MVC-rol | In de code |
|---|---|---|
| Presentatie | View | SvelteKit-pagina's in `web/src/routes`. De Node-server rendert ze eerst als HTML (server-side rendering), daarna neemt de browser het over |
| Controller | Controller | De `*Endpoints`-klassen in `api/Tapp.Api/<Onderdeel>/`. Iedere klasse koppelt URL's aan handlers, controleert rechten en invoer, en roept het model aan. |
| Model | Model | De entiteiten in `api/Tapp.Api/Data/` (domein), plus de DTO-records die de controller naar de view stuurt |
| Data | (onderdeel van Model) | `AppDbContext` (Entity Framework Core) en `UserManager` / `SignInManager` (ASP.NET Core Identity) |

Elke laag praat alleen met de laag eronder. De view kent alleen de JSON van de DTO's, niet de entiteiten.

In het diagram staan de handlers als methoden van de controllerklasse, met een naam die de actie beschrijft. In de code zijn het lambda's die in `MapXEndpoints()` worden geregistreerd. Het diagram toont de belangrijkste attributen en methoden; Identity-klassen staan er vereenvoudigd in.

![Gelaagd klassendiagram](diagrams/class-diagram.png)

Bron: [`diagrams/class-diagram.puml`](diagrams/class-diagram.puml)

**Toelichting bij de keuzes**

- *Compositie* (◆) bij `Product → OptionGroup → Option` en `Order → OrderLine`: de delen bestaan niet zonder het geheel. Verwijder je een product, dan verdwijnen de optiegroepen en opties ook. Dat staat ook zo in de database (`ON DELETE CASCADE`).
- `StockAmount` is een *value object*: het zegt "dit product verbruikt 1 fles cola zero". Het heeft geen eigen identiteit in het domein, en via deze klasse ontstaat de veel-op-veel-relatie tussen product en voorraaditem (zie 6.3).
- `OrderLine` kopieert naam, opties en prijs. Daardoor verandert een oude bestelling niet als het menu later wijzigt.

### 7.2 Sequentiediagram: bestelling plaatsen (UC-03)

Alleen klassen en methoden uit het klassendiagram worden gebruikt. `MenuPage` staat voor de pagina in de browser samen met de Node-server die het formulier ontvangt en de API aanroept.

![Sequentiediagram bestelling plaatsen](diagrams/sequence-place-order.png)

Bron: [`diagrams/sequence-place-order.puml`](diagrams/sequence-place-order.puml)

Een medewerker die namens een gast bestelt (UC-07), volgt hetzelfde pad. Het enige verschil is dat de medewerker een `guestId` meestuurt. `OrderEndpoints` zoekt die op tussen de gebruikers met de rol gast (`AppDbContext.Guests()`), en geeft 400 als de gast niet bestaat of geen gast is. De 18+-controle gebeurt op die gast. De limiet van 5 bestellingen per 10 seconden telt voor de medewerker.

### 7.3 Deploymentdiagram

Knopen (`«device»`, `«execution environment»`) zijn de hardware en de omgevingen waarin software draait; de artefacten zijn de bestanden die erop staan.

![Deploymentdiagram](diagrams/deployment.png)

Bron: [`diagrams/deployment.puml`](diagrams/deployment.puml)

- Drie containers, gestart met `docker compose`: `web` (SvelteKit op Node), `api` (ASP.NET Core) en `db` (PostgreSQL). Alleen `web` is van buiten bereikbaar.
- De browser praat alleen met `web`. Die stuurt elk verzoek naar `/api` door naar de API. Daardoor staat alles op hetzelfde adres (same origin): geen CORS nodig, en de inlogcookie werkt zonder extra instellingen.
- De database staat op het volume `db`. De sleutels waarmee de API de inlogcookies ondertekent, staan op het volume `keys`. Een nieuwe versie van een container kan daardoor worden gestart zonder dataverlies en zonder dat iemand opnieuw moet inloggen. De productfoto's (gepland) komen op een eigen volume van de API.
- Is de API niet bereikbaar, dan toont `web` een storingspagina.
- Bij gebruik buiten het eigen netwerk hoort er een reverse proxy met HTTPS (bijvoorbeeld Caddy of Traefik) vóór `web` (zie aanbevelingen).

### 7.4 API-overzicht

Dit overzicht koppelt de controllers aan de usecases en rollen.

| Methode en pad | Rol | UC |
|---|---|---|
| `POST /api/auth/login`, `POST /api/auth/logout`, `GET /api/auth/me` | Iedereen / ingelogd | UC-01 |
| `GET /api/users`, `POST /api/users`, `PUT /api/users/{id}`, `DELETE /api/users/{id}`, `POST /api/users/{id}/password` | Beheerder | UC-11 |
| `GET /api/guests` | Medewerker | UC-07 |
| `GET /api/menu` | Ingelogd | UC-02 |
| `GET /api/products`, `POST /api/products`, `PUT /api/products/{id}`, `DELETE /api/products/{id}` | Beheerder | UC-08 |
| `GET /api/stock` | Medewerker | UC-09 |
| `POST /api/stock`, `PUT /api/stock/{id}`, `DELETE /api/stock/{id}`, `POST /api/stock/{id}/corrections`, `GET /api/stock/{id}/log` | Beheerder | UC-09 |
| `GET /api/events/current` | Ingelogd | UC-03 |
| `GET /api/events`, `POST /api/events`, `GET /api/events/{id}/order-counts`, `POST /api/events/{id}/stop` | Beheerder | UC-10 |
| `POST /api/orders` | Ingelogd | UC-03, UC-07 |
| `GET /api/orders` | Ingelogd (gast: eigen) | UC-04, UC-05 |
| `PATCH /api/orders/{id}/status` | Medewerker | UC-06 |
| `GET /api/health` | Iedereen | (controle of de API en de database werken) |

*Medewerker* is hier ook de beheerder. `GET /api/events/current` en `GET /api/orders` geven 204 als er geen event loopt. Bij ongeldige invoer (400) staat per fout een code in het antwoord, zoals `NameTaken`; de frontend maakt daar een Nederlandse melding van.

---

## 8. Aanbevelingen

| # | Aanbeveling | Waarom | Prioriteit |
|---|---|---|---|
| A-02 | Zet elke nieuwe pagina in de lijst van `npm run validate:html` en haal de CSS voor de oplevering door de W3C-validator | De HTML van alle rollen wordt automatisch gecontroleerd, de CSS niet | Hoog |
| A-03 | Zet een reverse proxy met HTTPS vóór de container zodra de app buiten het eigen wifi-netwerk bereikbaar is | Wachtwoorden en de sessiecookie gaan nu onversleuteld over HTTP | Hoog (bij hosting) |
| A-04 | Voeg na de MVP live updates toe met Server-Sent Events (FE-15) | Het bord ververst nu elke 10 seconden; met SSE is een bestelling er direct. Zit in ASP.NET Core 10 en vraagt geen extra pakket in de frontend | Middel |
| A-05 | Bouw de 18+-aanvraag (FE-17) en de statistieken (FE-18) pas na de MVP | Could-eisen: handig, maar niet nodig om een feest te draaien | Laag |
| A-07 | Maak een dagelijkse back-up met `pg_dump`, en bewaar ook het fotovolume zodra er foto's zijn | Na een kapotte schijf is anders alles weg | Middel |
| A-08 | Zet bij hosting een eigen sterk `POSTGRES_PASSWORD` | Het standaardwachtwoord staat openbaar in `compose.yaml` | Hoog (bij hosting) |
| A-09 | Voer de gebruikerstest uit 3.1 uit vóór het eerste echte feest | Bruikbaarheid voor gasten die de app nooit gezien hebben is het grootste risico | Hoog |
