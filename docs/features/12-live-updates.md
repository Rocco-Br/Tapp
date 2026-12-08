# 12 Live updates

**Goal:** changes appear without refreshing: new orders on the board, progress for the guest, and changes to the menu and event.

**Role:** everyone.

## Acceptance criteria

- The server sends a signal through Server-Sent Events when something changes. The signal carries no data, only what changed. The frontend then reloads that list through the existing endpoints, so permissions stay as they are.
- Signals: `orders` (order placed or status changed), `menu` (product changed, hidden or deleted), `event` (started or stopped), `age-requests` (request made or handled, admin only).
- Live screens: board and detail, My orders, menu (including the switch to the waiting screen when the event stops) and the 18+ counter.
- Board: a short sound on a new order, with an on/off toggle on the board. Off by default; the choice is stored in the browser. Sound only starts after a click (browser rule).
- If the connection drops, the browser reconnects automatically (`EventSource`), and the 10 s polling from features 03 and 04 stays as a fallback.
- On desktop a small "Live" mark sits next to the event label while connected.

## Screens

No new screens.

## Rules

- Only logged-in users can open the stream.
- A guest only gets `orders`, `menu` and `event`; staff get the rest too.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 12a | `GET /api/live` (SSE, `TypedResults.ServerSentEvents`) with a singleton that passes signals on, plus test | API | Could |
| 12b | Send signals from orders, products, events and 18+ requests | API | Could |
| 12c | Frontend: one `EventSource` in the app basics, screens subscribe and reload; polling stays as fallback | Frontend | Could |
| 12d | Sound on a new order on the board, with on/off | Frontend | Could |

## Missing in the API

- The stream and the signals (12a, 12b).

## Open points

- Behind a reverse proxy (A-03) buffering must be off for `/api/live`.
