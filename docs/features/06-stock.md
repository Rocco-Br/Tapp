# 06 Stock

**Goal:** the admin keeps track of stock and sees what is running low; employees can look along (UC-09).

**Role:** admin (manage), employee (view only).

## Acceptance criteria

- List of stock items, alphabetical, with unit and quantity. Items at or below their threshold get the red label "Bijna op", and items at 0 get "Op".
- Employee: the list only, no buttons.
- Admin: new item (name, unit, threshold), edit and delete item. After saving "Voorraaditem opgeslagen" at the top, above the correction.
- A name can be used once, capitals do not matter: "Deze naam is al in gebruik."
- A new item starts at 0; the quantity only changes through a correction.
- Correction: amount with + or −, reason from quick buttons (Aangevuld, Kapot, Weggegooid, Telling) or free text. After saving "Voorraad bijgewerkt".
- Stock log per item: date and time, delta (+/−), reason, who. Newest first.
- Deleting is refused when a product or option uses the item: "Kan niet: dit item wordt gebruikt door een product."
- Desktop: table on the left, selected item with correction and log on the right. Mobile: list, item opens as its own page.

## Screens

| Screen | Wireframes |
|---|---|
| Stock | `11-voorraad-mobiel.svg`, `11-voorraad-desktop.svg` |

States: empty ("Nog geen voorraaditems.", the Nieuw button at the top is only there for the admin), search without results, correction below 0 ("De voorraad kan niet onder 0."), empty field ("Vul een naam in.").

## Rules

- Whole numbers (bottles, pieces, ml).
- Threshold defaults to 5, set per item.
- A correction is at most 1,000,000 either way.
- Orders deduct automatically and stop at 0 (UC-03); that does not go into the stock log. Starting an event with "Voorraad op 0 zetten" does (feature 08).

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 6a | `LowAt` (threshold, default 5) on `StockItem`, in request and DTO, migration, plus test | API | Could |
| 6b | Stock list with "Bijna op", read-only for employees | Frontend | Must |
| 6c | Add, edit and delete items (admin) | Frontend | Must |
| 6d | Correction with plus/minus and quick reasons | Frontend | Must |
| 6e | Stock log per item | Frontend | Should |

## Missing in the API

Nothing.

## Open points

- None.
