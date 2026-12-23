# 02 Menu and ordering (guest)

**Goal:** a guest browses the menu, fills a cart and places an order (UC-02, UC-03).

**Role:** guest. Feature 05 reuses the menu and cart for employees.

## Acceptance criteria

- The menu shows visible products per category under a heading, categories and products alphabetical (as `GET /api/menu` returns them).
- Category buttons stay at the top. "Alles" shows every category, a category button only that one.
- A product shows its picture, name, description, price and an 18+ label. Without a picture it shows a drawing that fits the name of its category (beer, wine, soft drink, snack, coffee, otherwise an empty glass). The row has the soft colour of the category.
- A product or option gets the label "Op" when the stock is too low for one portion. It can still be ordered, because the stock count is rough.
- A guest without 18+ still sees 18+ products, but without +, showing "Alleen 18+".
- A product without options goes into the cart with one tap; the + becomes a stepper (− n +).
- A product with options opens the options dialog: exactly one choice per group, set quantity, button "Toevoegen · € …".
- The same product with different options is a separate cart line.
- The cart bar appears as soon as the cart has items, with count and total. At 10 items every + is disabled and "Maximaal 10 stuks per bestelling." appears below the bar.
- The cart is stored per user in `localStorage` and survives a reload and an expired session.
- The cart has an order key that is stored with it and changes with every change to the cart. The server places an order with the same key only once.
- "Bestellen" shows a loading state and cannot be sent twice. On success the cart is emptied and the guest goes to My orders with "Bestelling #n geplaatst" (feature 03).
- On an error the guest stays in the cart and the contents are kept. Messages per design doc 5.8:
  - 409 no event: waiting screen "Er loopt nu geen event".
  - 400 product or option unavailable: "Een product is niet meer beschikbaar. Pas je wagen aan." The menu reloads; lines that no longer fit it get "Niet meer beschikbaar" and have to be removed first.
  - 403 18+: "Deze bestelling bevat 18+-producten."
  - 429: "Even rustig aan, probeer het zo opnieuw."
  - No connection: "Geen verbinding. De bestelling is misschien al binnen. Opnieuw proberen is veilig." with Opnieuw. If the cart changes after that: "Geen verbinding. De vorige bestelling is misschien al binnen. Kijk eerst bij de bestellingen."
- If no event is running (`GET /api/events/current` returns 204) the guest sees the waiting screen instead of the menu. It refreshes every 15 seconds.
- Staff who open `/menu` go to Bestellen (feature 05).

## Screens

| Screen | Wireframes |
|---|---|
| Menu | `02-menu-mobiel.svg`, `02-menu-desktop.svg`, `02-menu-mobiel-onder-18.svg` (guest under 18) |
| Cart | `03-winkelwagen-mobiel.svg`, `03-winkelwagen-desktop.svg` (with error) |
| Options | `04-opties-mobiel.svg`, `04-opties-desktop.svg` |
| No event | `07-geen-event-mobiel.svg`, `07-geen-event-desktop.svg` |

States: empty menu ("Er staat nog niets op het menu"), empty cart (bar hidden, on desktop "Je winkelwagen is leeg."), sending, the errors above.

## Rules

- At most 10 items per order, at most 5 orders per 10 seconds (server). Sending the same order again does not count.
- Prices in cents, shown as `€ 3,50`.
- Options have no surcharge.
- An order key is unique per user. It is not tied to the event.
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
