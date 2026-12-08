# 11 Stats per event

**Goal:** the admin sees, during or after an event, what was ordered and used.

**Role:** admin.

## Acceptance criteria

- Reached via Events: for the running event and for every previous event.
- Key figures as tiles: number of orders, number of items, total amount, number cancelled.
- Per product: count and amount, highest first. The top 10 also as horizontal bars (CSS, no library).
- Per guest: number of items and amount, highest first.
- Stock usage: per stock item how much the orders of this event deducted, with unit.
- Cancelled orders are not counted, except in their own tile.
- A product or guest that has since been deleted still shows with the name from then.

## Screens

No wireframe. Layout like the other admin screens: title with event name and date, tiles, then the tables stacked (mobile) or two side by side (desktop).

States: loading, event without orders ("In dit event is nog niets besteld."), event not found.

## Rules

- Amounts use the price stored on the order line, not the current product price.
- Product rows group by `ProductId` with the last known name; options are not counted separately.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 11a | Store the deduction per order (table `OrderStock`: order, stock item, amount) when placing, migration, plus test | API | Could |
| 11b | `GET /api/events/{id}/stats` with key figures, per product, per guest and stock usage, plus tests | API | Could |
| 11c | Stats screen with tiles and tables | Frontend | Could |
| 11d | Bar chart of the top 10 products | Frontend | Could |

## Missing in the API

- The deduction per order is not stored today. Usage cannot be recalculated from the order lines, because recipes can change and options are only stored as text (11a). Usage only counts from the moment 11a is live.
- The stats endpoint (11b). Guest names come from 4a.

## Open points

- CSV export stays in the backlog.
