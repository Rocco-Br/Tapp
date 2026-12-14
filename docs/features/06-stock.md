# 06 Stock

**Goal:** the admin keeps track of stock and sees what is running low; employees can look along (UC-09).

**Role:** admin (manage), employee (view only).

## Acceptance criteria

- List of stock items, alphabetical, with unit and quantity. Items at or below their threshold get the red label "Bijna op", and items at 0 get "Op".
- Employee: the list only, no buttons.
- Admin: new item (name, unit, threshold), edit and delete item.
- A new item starts at 0; the quantity only changes through a correction.
- Correction: amount with + or −, reason from quick buttons (Aangevuld, Kapot, Weggegooid, Telling) or free text. After saving "Voorraad bijgewerkt".
- Stock log per item: date and time, delta (+/−), reason, who. Newest first.
- Deleting is refused when a product or option uses the item: "Kan niet: dit item wordt gebruikt door een product."
- Desktop: table on the left, selected item with correction and log on the right. Mobile: list, item opens as its own page.

## Screens

| Screen | Wireframes |
|---|---|
| Stock | `11-voorraad-mobiel.svg`, `11-voorraad-desktop.svg` |

States: loading, empty ("Nog geen voorraaditems." with a Nieuw button for the admin), correction below 0 ("De voorraad kan niet onder 0"), empty field ("Vul een naam in.").

## Rules

- Whole numbers (bottles, pieces, ml).
- Threshold defaults to 5, set per item. Until 6a is built the UI uses a fixed 5.
- Orders deduct automatically and stop at 0 (UC-03); that does not go into the stock log.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 6a | `LowAt` (threshold, default 5) on `StockItem`, in request and DTO, migration, plus test | API | Could |
| 6b | Stock list with "Bijna op", read-only for employees | Frontend | Must |
| 6c | Add, edit and delete items (admin) | Frontend | Must |
| 6d | Correction with plus/minus and quick reasons | Frontend | Must |
| 6e | Stock log per item | Frontend | Should |

## Missing in the API

- Threshold per item (6a).

## Open points

- None.
