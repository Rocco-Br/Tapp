# 09 Users

**Goal:** the admin creates accounts for guests and staff and manages their role, 18+ and password (UC-11).

**Role:** admin.

## Acceptance criteria

- Alphabetical list with username, role and 18+, with a search field on name.
- New: username, password (with Tonen), role (Guest, Employee, Admin), 18+ toggle.
- Edit: username, role and 18+. A renamed user logs in with the new name.
- Set a new password for an existing user, with Tonen.
- Delete after confirmation. If the user has orders, the button is disabled with "Kan niet: … heeft al bestellingen geplaatst."
- The admin cannot edit or delete their own account here; that form is read-only with a pointer to Account.
- After saving "Gebruiker opgeslagen", after a new password "Wachtwoord ingesteld".
- Errors next to the field, all at once: "Vul een gebruikersnaam in.", "Deze naam is al in gebruik.", "Gebruik alleen letters, cijfers en - . _ @ +", "Vul een wachtwoord in.", "Het wachtwoord moet minimaal 6 tekens hebben."
- Desktop: table on the left, form on the right. Mobile: list, form as its own page.

## Screens

| Screen | Wireframes |
|---|---|
| Users | `15-gebruikers-mobiel.svg`, `15-gebruikers-desktop.svg` |

States: search without results, saving, the errors above.

## Rules

- Password at least 6 characters.
- A username has letters (accents allowed, such as "Zoë"), digits and `- . _ @ +`, no spaces. Capitals do not make it a different name.
- A new password also lifts a lockout and ends the sessions of that user.
- Identity error codes (`DuplicateUserName`, `InvalidUserName`, `PasswordTooShort`) are translated to Dutch messages in the frontend.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 9a | `HasOrders` in `UserDto`, so the list knows when delete is not possible, plus test | API | Should |
| 9b | `POST /api/users/{id}/password` (admin sets a new password), not for yourself, plus tests | API | Should |
| 9c | List with search | Frontend | Must |
| 9d | Create and edit (role, 18+), own account read-only | Frontend | Must |
| 9e | Delete with confirmation and the explanation for users with orders | Frontend | Should |
| 9f | Set a new password | Frontend | Should |
| 9g | Rename a user via `username` in `PUT /api/users/{id}`, plus tests | API + Frontend | Should |

## Missing in the API

Nothing.

## Open points

- None.
