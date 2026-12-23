# Tapp: Features

Priorities use MoSCoW:

- **Must**: the MVP. Without it a party cannot run on Tapp.
- **Should**: important, built right after the MVP.
- **Could**: nice to have, built when there is time.
- **Won't (now)**: ideas for later, not planned.

## 1. Overview

Tapp is an ordering app for home parties and small restaurants. Guests order food and drinks from their phone, and staff see orders arrive on a board.

- Web app (same codebase as a later PWA). UI is clean and friendly: a white page with black text, large rounded shapes and a soft colour per category and status. Products show their picture, or a drawing of their category. Light only for now.
- Scale: home use, max ~50 guests per event (usually ~25).
- Language: Dutch first.
- No payments. Orders store the price at order time so a tab/payment system can be added later without rewriting history.
- Single venue.

## 2. The MVP in one line

An admin creates users, products and stock items and starts an event. Guests log in, order from the menu and follow their order. Staff move orders across the board. Ordering deducts stock roughly, and the admin corrects stock by hand.

## 3. Priorities

Build in this order: all Must steps first (top to bottom), then Should, then Could. The step codes refer to the build steps in [`features/`](features/).

### Must (MVP)

| Area | What | Steps |
|---|---|---|
| Basics | Theme variables, API client, session, navigation per role | 1c, 1d |
| Login | Login screen, redirect per role, account screen with logout | 1e, 1f |
| Users | Admin lists, creates and edits users (role, 18+) | 9c, 9d |
| Stock | Stock list, add/edit/delete items, correction with reason | 6b, 6c, 6d |
| Products | Product list, form with plain fields, stock usage | 7a, 7b, 7d |
| Events | Start (carry over or empty) and stop an event | 8a, 8b |
| Ordering | Menu, cart, place order with error handling | 2a, 2b, 2c, 2e |
| My orders | Dates as UTC, guest's own order list with status | 3a, 3b |
| Order board | Guest names on orders, board with 10 s refresh, detail with status actions | 4a, 4c, 4d |

Also part of the MVP, enforced by the API: 18+ check on orders, price stored per order line, rough stock deduction, rate limit and max 10 items per order, storing a repeated order only once, hiding products.

### Should

| Area | What | Steps |
|---|---|---|
| Options | Option groups in the product form and the options dialog | 7e, 2d |
| Order on behalf | Staff order for a guest | 5a, 5b, 5c, 5d |
| Status rules | Server only allows valid status transitions | 4b |
| My orders | Refresh every 10 s | 3c |
| Users | Delete and rename users, admin password reset | 9a, 9e, 9b, 9f, 9g |
| Stock | Stock log per item | 6e |

### Could

| Area | What | Steps |
|---|---|---|
| Account | Own password change, dark theme, separate lockout message | 1b, 1h, 1g, 1a |
| Stock | Low-stock threshold per item (default 5) | 6a |
| Products | Product pictures | 7f, 7c |
| Events | List of previous events | 8c |
| 18+ requests | Guest requests 18+, admin approves or rejects | 10a to 10d |
| Stats | Stats per event: key figures, per product, per guest, stock usage | 11a to 11d |
| Live updates | Server-Sent Events instead of polling, sound on new order | 12a to 12d |
| PWA | Installable app | |

### Won't (now)

| Idea | Notes |
|---|---|
| Kitchen/bar split | Station per product, split or combined queue per event |
| Order notes | For example "no ice" |
| Table or location number | Per order |
| Push notifications | "Your order is ready" for guests, new-order alerts for staff |
| QR / magic-link login | Guests without passwords |
| CSV export | Event stats |
| Offline-tolerant ordering | Queue orders while the connection drops. Sending an order again by hand is already safe |
| Audit log | Admin actions |
| Payments / tabs | Running bill per guest, built on stored order prices |
| Venues | Multiple venues, each with own data |
| English UI | Dutch first |
| Order cancel/undo by guest | Short time window |
| Previous events in guest history | Guests only see the running event |
| Out-of-stock products hidden or blocked | Stock tracking is rough on purpose. They only get the label "Op" |

## 4. Roles

| Role | Can do in the MVP |
|---|---|
| Admin | Everything an employee can, plus users, products, stock and events |
| Employee | See the board and move orders, order for a guest, view stock |
| Guest | Browse the menu, order for themselves, see their own orders |

- Guests are created by an admin with a username and password.
- Each guest is flagged 18+ or not by the admin. 18+ products are refused for other guests, checked by the server.

## 5. Feature specs

Each feature is worked out in [`features/`](features/), with acceptance criteria, screens, rules, missing API parts and small build steps (one step per PR, each with its priority). Quoted UI texts are the Dutch app copy.

| # | Feature | Highest priority |
|---|---|---|
| 01 | [App basics, login and account](features/01-app-basics-login-account.md) | Must |
| 02 | [Menu and ordering (guest)](features/02-menu-and-ordering.md) | Must |
| 03 | [My orders](features/03-my-orders.md) | Must |
| 04 | [Order board and detail](features/04-order-board.md) | Must |
| 05 | [Ordering on behalf of a guest](features/05-order-on-behalf.md) | Should |
| 06 | [Stock](features/06-stock.md) | Must |
| 07 | [Products](features/07-products.md) | Must |
| 08 | [Events](features/08-events.md) | Must |
| 09 | [Users](features/09-users.md) | Must |
| 10 | [18+ requests](features/10-18plus-requests.md) | Could |
| 11 | [Stats per event](features/11-event-stats.md) | Could |
| 12 | [Live updates](features/12-live-updates.md) | Could |
