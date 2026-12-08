# 10 18+ requests

**Goal:** a guest without 18+ can request it; the admin approves or rejects after an ID check.

**Role:** guest (request), admin (review).

## Acceptance criteria

- A guest without 18+ sees the button "Ik ben 18+, vraag aan" on Account, and in the menu a link to the same action next to "Alleen 18+".
- After requesting: "Aanvraag verstuurd. De bar controleert je ID." The button becomes "Aanvraag loopt".
- At most one open request per guest.
- After a rejection the guest sees "Afgewezen" on Account and can request again.
- After approval the guest is 18+; the menu shows the + on 18+ products after the next load of `/api/auth/me`.
- At the top of Users a block "Aanvragen" shows name and time, with Approve or Reject. Without requests the block is hidden.
- The navigation shows a counter on Users (desktop) or More (mobile) while there are requests.

## Screens

No wireframe of its own. The block sits at the top of `15-gebruikers-*.svg`, the button on `06-account-*.svg`.

States: requesting, request pending, rejected, approved (button gone, 18+ label).

## Rules

- Only a guest without 18+ can request (checked by the server).
- Approving sets `Is18Plus` and clears the request. Rejecting sets the request to Rejected.
- The admin can also turn on 18+ without a request via feature 09; that clears an open request.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 10a | Field `AgeRequest` (None, Pending, Rejected) on `AppUser`, migration; in `/api/auth/me` and `UserDto` | API | Could |
| 10b | `POST /api/auth/age-request` (guest), `POST /api/users/{id}/age-request/approve` and `/reject` (admin), plus tests | API | Could |
| 10c | Request on Account and link in the menu | Frontend | Could |
| 10d | Requests block on Users and counter in the navigation | Frontend | Could |

## Missing in the API

- Everything: field, request, approve and reject (10a, 10b).

## Open points

- The counter only refreshes on navigation or after feature 12; no polling of its own.
