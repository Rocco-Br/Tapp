# 04 Order board and detail

**Goal:** staff see all orders of the running event and move them forward (UC-05, UC-06).

**Role:** employee and admin.

## Acceptance criteria

- Three columns (desktop) or tabs with a counter (mobile): New, Preparing, Served.
- A card shows number, guest name, the ordered items with picture or drawing ("2× Cola (Zero)") and waiting time ("2 min geleden"). After 10 minutes in New or Preparing the waiting time gets a black label. Served and cancelled orders show the time of the order.
- An order that arrived since the previous refresh gets the label "Nieuw binnen".
- New and Preparing: oldest first. Served and Cancelled share the last column, newest first, the last 5 with "Toon alle n".
- The board refreshes every 10 seconds while visible and follows when the event stops or another one starts (feature 12 replaces this).
- Tapping a card opens the detail: number, status, guest, time, who placed it, lines with options and price, total.
- In the detail: a button for the next step (Start bereiding, Geserveerd), Annuleer bestelling after confirmation (Terug closes the question), and one step back (Preparing → New, Served → Preparing).
- Cancelled is final.
- Desktop: detail as a panel on the right, the board stays visible. Mobile: own page with a link back, the tab bar stays.
- An order that is not on the board, for example from an earlier event, leads back to the board.
- Button "Bestellen namens gast" to feature 05.

## Screens

| Screen | Wireframes |
|---|---|
| Board | `08-bord-mobiel.svg`, `08-bord-desktop.svg`, `08-bord-desktop-leeg.svg` (empty column) |
| Detail | `09-bestelling-detail-mobiel.svg`, `09-bestelling-detail-desktop.svg` |

States: empty column ("Geen nieuwe bestellingen. Nieuwe bestellingen verschijnen hier vanzelf.", "Niets in bereiding.", "Nog niets geserveerd."), no event ("Er loopt nu geen event" with a link to Events for the admin), refresh failed (last board stays, short message), status change failed (message, status unchanged), someone else was first ("Deze stap kan niet meer. De status is al aangepast.").

## Rules

- Running event only.
- Transitions: New ↔ Preparing ↔ Served, and from New or Preparing to Cancelled. The server enforces this.
- Cancelling does not return stock (rough tracking, see UC-03).

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 4a | `GuestName` and `PlacedByName` in `OrderDto` (also used by My orders and stats), plus test | API | Must |
| 4b | `PATCH /api/orders/{id}/status` only allows valid transitions, otherwise 409, plus tests | API | Should |
| 4c | Board: columns/tabs, cards, waiting time, label for new orders, empty state, 10 s refresh | Frontend | Must |
| 4d | Detail: panel or page, lines and total, next step, back, cancel with confirmation | Frontend | Must |

## Missing in the API

Nothing.

## Open points

- The kitchen/bar split moved to Later.
