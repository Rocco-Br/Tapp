# 02 Menu and ordering (guest)

**Goal:** a guest browses the menu, fills a cart and places an order (UC-02, UC-03).

**Role:** guest. Feature 05 reuses the menu and cart for employees.

## Acceptance criteria

- The menu shows visible products per category under a heading, categories and products alphabetical (as `GET /api/products` already returns them).
- Category buttons stay at the top and jump to the heading.
- A product shows a picture (or an icon if there is none), name, description, price and an 18+ label.
- A guest without 18+ still sees 18+ products, but without +, showing "Alleen 18+".
- A product without options goes into the cart with one tap; the + becomes a stepper (− n +).
- A product with options opens the options dialog: exactly one choice per group, set quantity, button "Toevoegen · € …".
- The same product with different options is a separate cart line.
- The cart bar appears as soon as the cart has items, with count and total. At 10 items every + is disabled and "Maximaal 10 stuks per bestelling." is shown.
- The cart is stored per user in `localStorage` and survives a reload and an expired session.
- "Bestellen" shows a loading state and cannot be sent twice. On success the cart is emptied and the guest goes to My orders with "Bestelling #n geplaatst" (feature 03).
- On an error the guest stays in the cart and the contents are kept. Messages per design doc 5.8:
  - 409 no event: waiting screen "Er loopt nu geen event".
  - 400 product unavailable: reload the menu; lines whose product is gone get "Niet meer beschikbaar".
  - 403 18+: "Deze bestelling bevat 18+-producten."
  - 429: "Even rustig aan, probeer het zo opnieuw."
  - No connection: "Geen verbinding. Je bestelling is niet verstuurd." with Opnieuw.
- If no event is running (`GET /api/events/current` returns 404) the guest sees the waiting screen instead of the menu.

## Screens

| Screen | Wireframes |
|---|---|
| Menu | `02-menu-mobiel.svg`, `02-menu-desktop.svg`, `02-menu-mobiel-donker.svg` (guest under 18) |
| Cart | `03-winkelwagen-mobiel.svg`, `03-winkelwagen-desktop.svg` (with error) |
| Options | `04-opties-mobiel.svg`, `04-opties-desktop.svg` |
| No event | `07-geen-event-mobiel.svg`, `07-geen-event-desktop.svg` |

States: menu loading, empty menu ("Er staat nog niets op het menu"), empty cart (bar hidden), sending, the errors above.

## Rules

- At most 10 items per order, at most 5 orders per 10 seconds (server).
- Prices in cents, shown as `€ 3,50`.
- Options have no surcharge.
- The price in the cart always comes from the last loaded menu, not from the moment the item was added.
- 18+ is checked by the server; the UI only helps.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 2a | Show the menu: category buttons, headings, product rows, 18+ label and "Alleen 18+" | Frontend | Must |
| 2b | Cart store (per user in `localStorage`), + and stepper in the menu, cart bar | Frontend | Must |
| 2c | Open the cart (sheet on mobile, column on desktop): quantities, remove line, total, counter "x van max. 10" | Frontend | Must |
| 2d | Options dialog: one choice per group, quantity, add | Frontend | Should |
| 2e | Place the order: send, loading state, all error messages, waiting screen when no event, go to My orders | Frontend | Must |

## Missing in the API

Nothing. The 400 for an unavailable product does not name the product; the frontend handles that by reloading the menu.

## Open points

- None.
