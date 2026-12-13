# Tapp

Ordering app for parties and restaurants.

## Stack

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

See [docs/FEATURES.md](docs/FEATURES.md) for scope and [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for diagrams of the components, order flow and data model.

## Run

```bash
docker compose up --build
```

The app runs at http://localhost:8080. Log in as `admin` with password `admin123`. Set `ADMIN_USERNAME` and `ADMIN_PASSWORD` to choose the first admin, `POSTGRES_PASSWORD` to change the database password, and `ORIGIN` when the app is reached on another address.

Development:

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

`npm run format` fixes the formatting of the web app, `dotnet format` that of the API. `validate:html` starts the built app and checks the server-rendered pages with `html-validate`; add new pages to the list in `web/scripts/validate-html.js`.
