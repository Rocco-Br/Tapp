# 07 Products

**Goal:** the admin manages the menu: products, pictures, option groups and what they use from stock (UC-08).

**Role:** admin.

## Acceptance criteria

- List per category, alphabetical, with name, price, 18+ and visibility. Hidden products are dimmed with the label "Verborgen".
- Form: name, description, category (text field with existing categories as suggestions), price in euros, toggles for 18+ and Hidden.
- Stock usage: one or more stock items with an amount (for example Cola 1 bottle, or Rum 40 ml and Cola 200 ml).
- Option groups: a group with a name and at least one option; each option can have its own stock usage (for example Zero: 1 bottle of Cola Zero).
- Planned (7c): upload a picture (jpg, png or webp up to 2 MB) and replace it. Preview shown right away.
- A category that other products already use is saved in their spelling, so "bier" joins "Bier" and the menu shows one heading.
- Delete after confirmation, with the hint "Liever verbergen? Dan kun je hem later terugzetten." Old orders keep their name and price.
- After saving "Product opgeslagen". Errors next to the field ("Vul een naam in.", "Vul een prijs in.", "Maximaal € 1000.").
- Desktop: table on the left, form on the right. Mobile: list, form as its own page.

## Screens

| Screen | Wireframes |
|---|---|
| Products | `12-producten-mobiel.svg`, `12-producten-desktop.svg` |
| Product form | `13-product-formulier-mobiel.svg` (desktop: right side of `12-producten-desktop.svg`) |

States: empty ("Nog geen producten."), search without results, saving, and for 7c upload too large or wrong type.

## Rules

- Price from € 0 to € 1000, entered as `3,50` or `3.50` and sent in cents.
- Names of option groups and options are at most 50 characters.
- A new product must be saved before it can get a picture (the upload endpoint needs an id). The form saves first and uploads after.
- Option group and option ids stay stable when editing; the frontend sends them back.

## Build steps

| Step | What | Type | Priority |
|---|---|---|---|
| 7a | Product list per category with labels | Frontend | Must |
| 7b | Form with the plain fields: add, edit, delete | Frontend | Must |
| 7c | Upload and replace the picture | API + Frontend | Could |
| 7d | Product stock usage | Frontend | Must |
| 7e | Option groups and options with their own stock usage | Frontend | Should |

## Missing in the API

- Storing and serving the picture (7c).

## Open points

- None.
