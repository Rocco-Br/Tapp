# 03 My orders

**Goal:** a guest sees their own orders in the running event and how far along they are (UC-04).

**Role:** guest.

## Acceptance criteria

- Only orders from the running event, newest first (as `GET /api/orders` already returns them).
- After ordering, "Bestelling #n geplaatst" is shown at the top.
- Active orders (New, Preparing) show number, time, lines with options, total and a progress bar New → Preparing → Served.
- Finished orders (Served, Cancelled) are listed compactly below with a status label.
- The list refreshes every 10 seconds while the screen is open and visible. Feature 12 replaces this with push.
- Times are in the device's time zone ("om 21:38").
- A guest cannot change or cancel anything.

## Screens

| Screen | Wireframes |
|---|---|
| My orders | `05-mijn-bestellingen-mobiel.svg`, `05-mijn-bestellingen-desktop.svg`, `05-mijn-bestellingen-mobiel-donker.svg` |

States: loading, empty ("Nog niets besteld. Kies iets uit het menu." with button Naar menu), no event ("Er loopt nu geen event"), refresh failed (last list stays, short message).

## Rules

- Status always as a word plus a colour (design doc 5.4).
- The total comes from the API (`TotalCents`), not calculated in the frontend.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 3a | Dates as UTC with `Z` in all API responses (EF value converter or `DateTimeKind.Utc` on read), plus test | API | Must |
| 3b | List with active and finished orders, progress bar, confirmation message, empty state | Frontend | Must |
| 3c | Refresh every 10 s while the page is visible (`visibilitychange`) | Frontend | Should |

## Missing in the API

- Dates are returned without a time zone, so the browser reads them as local time (3a). This applies to the whole API, including events and the stock log.

## Open points

- Cancelling by the guest stays in the backlog.
