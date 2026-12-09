# 01 App basics, login and account

**Goal:** everyone can log in, lands on the right start screen for their role, sees the navigation for their role and can view their account. Every other feature builds on this.

**Role:** everyone (guest, employee, admin).

## Acceptance criteria

- A user who is not logged in lands on the login screen from any address.
- After login a guest goes to the menu, an employee or admin to the order board.
- A wrong password shows "Gebruikersnaam of wachtwoord klopt niet. Probeer het opnieuw." There is no counter of remaining attempts.
- After 5 failed attempts the account is locked for 5 minutes and the user sees "Te veel pogingen. Probeer het over een paar minuten opnieuw."
- An expired session (401 on any request) sends the user to login with "Je bent uitgelogd. Log opnieuw in." The cart is kept.
- Navigation depends on role and width (tab bar below 64rem, top bar above), see design doc 5.2.
- On desktop the running event, or "Geen event", is shown top right.
- Account shows username, role and 18+. The user picks light or dark, changes their password and logs out.
- Light is the default. The dark choice is stored in the browser and applies immediately, without a flash on load.

## Screens

| Screen | Wireframes |
|---|---|
| Login | `01-inloggen-mobiel.svg`, `01-inloggen-desktop.svg` |
| Account | `06-account-mobiel.svg`, `06-account-desktop.svg` |
| More (admin, mobile) | `16-meer-mobiel.svg` |
| Navigation | Tab bar and top bar on every wireframe |

States: logging in (button shows loading, cannot be clicked twice), error, locked, session expired.

## Rules

- Password: at least 6 characters, no other requirements (Identity password options).
- Changing the password asks for the current password and the new one twice.
- The username cannot be changed.
- UI text is Dutch.

## Build steps

One step is one sub-chat and one PR.

| Step | What | Type | Priority |
|---|---|---|---|
| 1a | `POST /api/auth/login` returns 423 for a locked account (`result.IsLockedOut`), plus test | API | Could |
| 1b | `POST /api/auth/password` (current and new password) for the logged-in user, plus tests | API | Could |
| 1c | Frontend basics: colour variables from 5.4 and font sizes from 5.5 in `app.css`, API client with cookies that sends 401 to `/inloggen`, session from `GET /api/auth/me` | Frontend | Must |
| 1d | Navigation per role: tab bar, top bar with event label, and the More screen for the admin | Frontend | Must |
| 1e | Login screen with error and lockout messages, redirect per role | Frontend | Must |
| 1f | Account screen: show details and log out | Frontend | Must |
| 1g | Light or dark theme (`data-theme` on `<html>`, choice in `localStorage`) | Frontend | Could |
| 1h | Change password on the account screen | Frontend | Could |

## Missing in the API

- Separate status for a locked account (1a).
- Endpoint to change your own password (1b).

## Open points

- The local WIP commit on `features/frontend-basis` already has an API client, navigation and a theme helper. Steps 1c and 1d may start from it, but the colours must move to the new scheme.
- The Account wireframe has no block yet for changing the password and the 18+ request (feature 10).
