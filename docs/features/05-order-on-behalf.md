# 05 Ordering on behalf of a guest

**Goal:** an employee places an order for a guest, for example when the guest has no phone at hand (UC-07).

**Role:** employee and admin.

## Acceptance criteria

- First the employee picks a guest from a searchable list. Each guest shows 18+ or "Onder 18".
- Then the menu and cart from feature 02 appear, with a bar "Je bestelt namens sanne (18+)" and an Andere gast button. On desktop the guest list stays on the left instead of that button.
- 18+ products follow the 18+ status of the chosen guest, not the employee's.
- Picking another guest empties the cart after confirmation, if it has items.
- If the chosen guest has been deleted, the employee returns to the list with "Deze gast bestaat niet meer."
- After placing the order the employee returns to the board with "Bestelling #n geplaatst voor sanne". Cart and chosen guest are cleared.
- The order detail shows who placed the order when that is not the guest (feature 04).

## Screens

| Screen | Wireframes |
|---|---|
| Pick guest and order | `10-bestellen-namens-mobiel.svg`, `10-bestellen-namens-desktop.svg` |

States: no guests ("Er zijn nog geen gasten. Een beheerder maakt ze aan bij Gebruikers."), search without results ("Geen resultaten voor '…'"), no event, plus the errors from feature 02.

## Rules

- Only for users with the Guest role. The server checks this too.
- Same limits as a guest: 10 items, 5 orders per 10 s (per employee), and an order that is sent again is placed once.
- There is one cart per guest and employee.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 5a | `GET /api/guests` for staff: id, username and 18+ of all guests, alphabetical, plus test | API | Should |
| 5b | `POST /api/orders` rejects a `GuestId` that is not a guest (400), plus test | API | Should |
| 5c | Pick guest: list with search and 18+ labels | Frontend | Should |
| 5d | Reuse menu and cart with the on-behalf bar, Andere gast, back to the board after ordering | Frontend | Should |

## Missing in the API

Nothing.

## Open points

- None.
