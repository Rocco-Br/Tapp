# Architecture

Three small diagrams of the minimal stack. See the [README](../README.md) for the reasoning behind the choices. The class diagrams are in the [design document](ontwerp.md#71-gelaagd-klassendiagram) (Dutch).

## 1. Components

Three containers started with `docker compose`. The browser only talks to `web`, which renders pages on the server and forwards `/api` to the API. Everything is on one origin, so there is no CORS and the Identity cookie just works. The keys that sign that cookie are on their own volume, so a new API container keeps everyone logged in. When `web` cannot reach the API it shows an outage page and keeps the cookie. Dashed boxes are planned, not built yet.

```mermaid
flowchart LR
    phone["Guest / staff phone<br/>browser"]
    pwa["PWA install"]:::planned

    subgraph compose["docker compose"]
        web["web<br/>SvelteKit on Node (SSR)<br/>forwards /api"]
        api["api<br/>ASP.NET Core<br/>Identity cookie auth<br/>REST endpoints, OpenAPI"]
        sse["Server-Sent Events"]:::planned
        db[("db<br/>PostgreSQL")]
        keys[("keys volume<br/>cookie signing keys")]
    end

    phone -- "HTTP(S), same origin" --> web
    pwa -.-> phone
    web -- "HTTP, JSON" --> api
    api -- "EF Core (Npgsql)" --> db
    api --> keys
    api -.-> sse
    sse -.-> web

    classDef planned stroke-dasharray: 5 5
```

## 2. Order flow

`POST /api/orders` for a guest (or staff ordering on a guest's behalf). Every check happens on the server. Stock never blocks an order: quantities just stop at 0. The web app sends a key with every order that stays the same until the cart changes, so sending an order again after a lost reply never places it twice.

```mermaid
sequenceDiagram
    actor Guest
    participant API
    participant DB as PostgreSQL

    Guest->>API: POST /api/orders (lines, option ids, key)
    API->>API: Logged in
    API->>DB: Look up an order by this user with the same key
    alt already placed
        API-->>Guest: 201 Created (the first order)
    end
    API->>API: Rate limit (5 per 10 s per user)
    API->>DB: Load the guest the order is for
    API->>DB: Load running event
    alt no running event
        API-->>Guest: 409
    end
    API->>API: Cart size (1 to 10 items), quantities >= 1
    API->>DB: Load products with option groups and stock
    API->>API: 18+ check on the guest the order is for
    API->>API: Exactly one option per group
    API->>DB: Begin transaction, lock the event against stopping
    API->>DB: Deduct stock (floor at 0)
    API->>DB: Insert order with lines (name, options, price copied) and key
    API->>DB: Commit
    API-->>Guest: 201 Created (order id and total)
```

Failed checks return 400 (validation), 403 (guest mismatch or 18+) or 429 (rate limit). Staff must pass the `guestId` of a user with the Guest role; a guest may only order for themselves. If two requests with the same key arrive at once, a unique index lets one through and the other gets that same order back.

## 3. Data model

Key fields only. `AppUser` is the ASP.NET Core Identity user with an extra `Is18Plus` flag. `StockAmount` is an owned type stored per product or option (how much of a stock item one unit uses). `OrderLine` copies the product name, options and price at order time, so later menu edits never change history. `ProductPicture` holds the image itself in a table of its own, so loading products never loads pictures. A new picture gets a new id, so the browser can cache each one for a year.

```mermaid
erDiagram
    AppUser {
        string Id PK
        bool Is18Plus
    }
    Event {
        int Id PK
        string Name
        datetime EndedAt "null while running, only one null"
    }
    Order {
        int Id PK
        int EventId FK
        string GuestId FK
        string PlacedById FK
        string Status "New, Preparing, Served, Cancelled"
        uuid Key "unique per PlacedById"
    }
    OrderLine {
        int Id PK
        int ProductId
        string ProductName "snapshot"
        int UnitPriceCents "snapshot"
        int Quantity
    }
    Product {
        int Id PK
        string Name
        string Category
        int PriceCents
        bool Is18Plus
        bool IsHidden
        uuid PictureId FK "null without a picture"
    }
    ProductPicture {
        uuid Id PK
        string ContentType "jpeg, png or webp"
        bytes Bytes "max 2 MB"
    }
    OptionGroup {
        int Id PK
        string Name
    }
    Option {
        int Id PK
        string Name
    }
    StockAmount {
        int StockItemId FK
        int Amount
    }
    StockItem {
        int Id PK
        string Name
        int Quantity
        int LowAt
    }
    StockLogEntry {
        int Id PK
        int StockItemId FK
        int Delta
        string Reason
    }

    Event ||--o{ Order : has
    AppUser ||--o{ Order : "ordered for (guest)"
    AppUser ||--o{ Order : "placed by"
    Order ||--|{ OrderLine : contains
    Product |o--o| ProductPicture : shows
    Product ||--o{ OptionGroup : has
    OptionGroup ||--|{ Option : has
    Product ||--o{ StockAmount : deducts
    Option ||--o{ StockAmount : "deducts extra"
    StockAmount }o--|| StockItem : of
    StockItem ||--o{ StockLogEntry : "changes logged"
```
