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
- After saving "Gebruiker opgeslagen". Errors next to the field: name already taken, password shorter than 6 characters.
- Desktop: table on the left, form on the right. Mobile: list, form as its own page.

## Screens

| Screen | Wireframes |
|---|---|
| Users | `15-gebruikers-mobiel.svg`, `15-gebruikers-desktop.svg` |

States: loading, search without results, saving, the errors above.

## Rules

- Password at least 6 characters.
- Identity error codes (`DuplicateUserName`, `PasswordTooShort`) are translated to Dutch messages in the frontend.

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

- Whether a user has orders (9a). Without it the frontend only finds out after a failed delete.

## Open points

- None.
