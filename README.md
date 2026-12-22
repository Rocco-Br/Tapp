<div align="center">

# 🍻 Tapp

**Order drinks and food at a party, straight from your phone.**

Guests order from the menu, staff watch orders land on a live board, and the stock keeps count along the way.

[![CI](https://github.com/Rocco-Br/Tapp/actions/workflows/ci.yml/badge.svg)](https://github.com/Rocco-Br/Tapp/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![SvelteKit](https://img.shields.io/badge/SvelteKit-SSR-FF3E00?logo=svelte&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?logo=typescript&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/docker%20compose-2496ED?logo=docker&logoColor=white)

<img src="docs/wireframes/02-menu-mobiel.svg" alt="Menu on a phone" width="200">
&nbsp;
<img src="docs/wireframes/05-mijn-bestellingen-mobiel.svg" alt="My orders on a phone" width="200">
&nbsp;
<img src="docs/wireframes/08-bord-mobiel.svg" alt="Order board on a phone" width="200">

<sub>Wireframes: menu, my orders and the order board.</sub>

</div>

## ✨ What it does

Tapp is an ordering app for home parties and small restaurants, built for up to ~50 guests per event.

| Who | What they get |
|---|---|
| 🙋 **Guest** | Browse the menu, fill a cart, place an order and follow its status |
| 🧑‍🍳 **Staff** | An order board to move orders from new to done, and ordering on behalf of a guest |
| 🛠️ **Admin** | Users, products, stock and events, all in one place |

Under the hood the API enforces the rules that matter: 18+ checks, stock deduction, a price stored per order line, and a rate limit with max 10 items per order. The full scope and priorities live in [docs/FEATURES.md](docs/FEATURES.md).

## 🧱 How it fits together

```mermaid
flowchart LR
    phone["📱 Browser"] -- "HTTPS, same origin" --> web["web<br/>SvelteKit SSR<br/>forwards /api"]
    web -- "JSON" --> api["api<br/>ASP.NET Core<br/>Identity cookies"]
    api -- "EF Core" --> db[("db<br/>PostgreSQL")]
```

The browser only ever talks to `web`, so cookies just work and there is no CORS. More diagrams (order flow, data model, class diagram) are in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## 🧰 Stack

Sized for home use: max ~50 guests per event. Keep it small, add nothing without a concrete need.

| Part | Choice | Why |
|---|---|---|
| Backend | ASP.NET Core minimal API (net10, LTS) | .NET is the backend language for the course |
| Database | PostgreSQL via EF Core (Npgsql) | Real database server with enforced lengths and proper booleans and dates |
| API docs | Built-in OpenAPI, Scalar UI in development | Browse and try the API at `/scalar` |
| Auth and roles | ASP.NET Core Identity, cookies | Admin, employee, guest. Admin creates users, no sign-up flow |
| Rate limiting | Built-in ASP.NET Core rate limiter | Order spam prevention |
| 18+ and stock rules | Enforced server-side only | Never trust the UI |
| Frontend | SvelteKit with server-side rendering (adapter-node), TypeScript | Full HTML from the server, so every page validates at validator.w3.org |
| API types | `openapi-typescript`, generated from the OpenAPI document | Frontend and API share one contract |
| Styling | Plain CSS in `web/src/app.css`, custom properties for colors and sizes | Kept apart from the HTML and W3C-valid |
| Live updates | Server-Sent Events (later) | Built into ASP.NET Core 10, `EventSource` in the browser |
| Hosting | `docker compose`: web, api and db | One command to start. Only `web` is published, it forwards `/api`: same origin, simple cookies |
| Tests | xUnit with Testcontainers (API) | Tests run against a real Postgres |

Left out on purpose: microservices, separate auth server, Redis, message queue, UI library, i18n library (add when English arrives), state library.

## 🚀 Run

```bash
docker compose up --build
```

Open http://localhost:8080 and log in as `admin` with password `admin123`.

| Variable | Sets |
|---|---|
| `ADMIN_USERNAME`, `ADMIN_PASSWORD` | The first admin |
| `POSTGRES_PASSWORD` | The database password |
| `ORIGIN` | The address the app is reached on, when not localhost |

## 🛠️ Develop

```bash
docker compose up -d db
cd api/Tapp.Api && dotnet run
cd web && npm run dev
```

The API runs at http://localhost:5105, with its OpenAPI reference at `/scalar`. The web dev server forwards `/api` to it. After changing the API, run `npm run api:types` in `web/` to regenerate the TypeScript types. `dotnet test` in `api/` needs Docker, because the tests start their own Postgres.

Checks (also run by CI on every pull request):

```bash
cd api && dotnet format --verify-no-changes && dotnet test
cd web && npm run lint && npm run check && npm run build && npm run validate:html
```

Every push to `main` that passes CI publishes the images to GitHub Container Registry, and the Raspberry Pi picks them up: see [deploy/pi/README.md](deploy/pi/README.md).

`npm run format` fixes the formatting of the web app, `dotnet format` that of the API. `validate:html` starts the built app and checks the server-rendered pages with `html-validate`; add new pages to the list in `web/scripts/validate-html.js`.

## 📚 Docs

- [Features and priorities](docs/FEATURES.md), with a build step per feature in [docs/features](docs/features)
- [Architecture](docs/ARCHITECTURE.md): components, order flow and data model
- [Wireframes](docs/wireframes) for every screen, mobile and desktop
- [Design document](docs/ontwerp.md) (Dutch)
