# 08 Events

**Goal:** the admin starts and stops an event; ordering only works while an event is running (UC-10).

**Role:** admin.

## Acceptance criteria

- When an event is running: name, start time, number of orders and the button "Event stoppen".
- Stopping asks for confirmation. If there are open orders (New or Preparing) the confirmation names the count ("Er staan nog 3 open bestellingen.") and warns that guests and staff no longer see them afterwards. The count is refreshed when the question opens. The orders keep their status.
- When no event is running: warning "Er loopt nu geen event. Gasten kunnen niet bestellen." and the form to start one.
- Starting: name plus the choice "Voorraad meenemen" (default) or "Voorraad op 0 zetten". With the second, the form says every item gets a line in the stock log (items that were already at 0 do not).
- After starting or stopping a short message ("Event gestart", "Event gestopt").
- Previous events listed below: name, date and duration. Planned: clicking one opens the stats (feature 11).
- An event's name cannot be changed after it starts.

## Screens

| Screen | Wireframes |
|---|---|
| Events | `14-events-mobiel.svg` (running), `14-events-desktop.svg` (no event, start form) |

States: no previous events ("Nog geen eerdere events."), empty name ("Vul een naam in."), 409 another admin already started one ("Er loopt al een event." and reload the screen).

## Rules

- At most one event runs at a time (the server enforces this).
- The number of orders and open orders comes from `GET /api/events/{id}/order-counts`.
- An order and a stop at the same moment cannot cross: an order is either placed before the stop or refused.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 8a | Show the running event and stop it with confirmation | Frontend | Must |
| 8b | Start form with the stock choice | Frontend | Must |
| 8c | List of previous events (clickable once feature 11 exists) | Frontend | Could |

## Missing in the API

Nothing.

## Open points

- None.
