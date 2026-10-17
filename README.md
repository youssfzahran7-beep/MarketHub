# MarketHub API 🛒

A **multi-vendor e-commerce marketplace** backend built with **ASP.NET Core Web API** using **Clean Architecture**. It supports selling products from multiple vendors, along with a shopping cart, orders, and full JWT authentication.

---

## 🏗️ Architecture (Clean Architecture)

The solution is split into 4 projects, each with a single responsibility. Dependencies always point inward:

```
MarketHub.slnx
│
├── MarketHub.Api            → Presentation layer (Controllers, Middleware, Swagger)
├── MarketHub.Application    → Business logic layer (CQRS Commands/Queries, DTOs, Validation)
├── MarketHub.Domain         → Core layer (Entities, Enums, Domain Events)
└── MarketHub.Infrastructure → Data layer (EF Core, Repositories, JWT, Identity, Migrations)
```

| Project | Responsibility | Depends on |
|---|---|---|
| **Domain** | Core entities (Product, Order, Cart...) and Domain Events | Nothing |
| **Application** | Use cases via CQRS (Command/Query + Handler) and repository interfaces | Domain |
| **Infrastructure** | Interface implementations: database, repositories, JWT generation, Identity | Application, Domain |
| **Api** | Endpoints (REST), authentication, error handling | Application, Infrastructure |

---

## 🛠️ Tech Stack

- **ASP.NET Core 10** — Web API
- **Entity Framework Core 10** + **SQL Server** — database
- **MediatR** — CQRS pattern (separating commands from queries)
- **FluentValidation** — input validation
- **ASP.NET Core Identity** — user and role management
- **JWT (Access + Refresh Tokens)** — authentication
- **Swagger / Swashbuckle** — API documentation and testing
- **Optimistic Concurrency** — via the `RowVersion` column on products

---

## ✨ Key Features

### 1. Authentication & Authorization
- User registration and login issuing a **JWT** with a **Refresh Token** that has an expiration date.
- `POST /api/auth/refresh` rotates the refresh token (the old one is revoked) and issues a fresh token pair.
- The **Admin** role can never be self-assigned during registration — it is only created by seeding.
- Three roles seeded automatically at startup:
  - **Admin** — a default admin account is created from configuration.
  - **Vendor** — the merchant who adds and manages products.
  - **User** — the customer who shops and places orders.
- The Authorization button is enabled in Swagger so you can paste your token directly.

### 2. Products
- Add / update / delete products (Vendor only).
- **Soft Delete** — records are flagged with `IsDeleted` instead of being removed.
- Product listing with **Pagination**.
- Each product is linked to a **Category** and a **Vendor**.

### 3. Categories
- Full CRUD management for categories.

### 4. Cart
- Each customer has a single **Active Cart**.
- Add products with quantities, view the current cart, and clear it.

### 5. Orders
- **Checkout** — converts the active cart's contents into an order with a shipping address.
- Orders start as `Pending` and their status can be updated (see `OrderStatus`).
- Customers can view their own orders; vendors can view order items for their products.
- Placing an order raises a **Domain Event** (`OrderPlacedEvent`), handled by `OrderPlacedEventHandler` in the Infrastructure layer.

### 6. Concurrency Support ⚡
The code is built to stay correct when many users act on the same data at the same time:

- **Optimistic Concurrency** — the `Product` entity carries a `RowVersion` column (configured with `IsRowVersion()` in EF Core). Every update checks the version the client originally read; if another user changed the product in the meantime, EF Core throws `DbUpdateConcurrencyException` instead of silently overwriting.
- **Transactional Checkout** — placing an order runs inside a **database transaction**: stock is validated and decremented, the order is created, and the cart is cleared atomically. Either all of it succeeds or nothing does.
- **Conflict Handling** — if two customers try to buy the last units of the same product simultaneously, the loser gets a clear "concurrency conflict — please review your cart and try again" error returned as **HTTP 409 Conflict**, and the transaction is rolled back so stock is never corrupted.
- **Client-supplied Version Tokens** — product updates accept the caller's `RowVersion`, so a stale edit (made against an old version of the product) is rejected rather than clobbering newer changes.

### 7. Unified Error Handling
- `ExceptionMiddleware` intercepts any unhandled exception and returns a consistent JSON response instead of ASP.NET's default responses.

---

## 📡 Main REST Endpoints

| Module | Method | Route | Purpose |
|---|---|---|---|
| Auth | POST | `/api/auth/register` | Register a new user |
| Auth | POST | `/api/auth/login` | Log in and issue a token |
| Auth | POST | `/api/auth/refresh` | Exchange a refresh token for a new token pair |
| Products | GET | `/api/products/getall` | List products with pagination |
| Products | GET | `/api/products/getbyid/{id}` | Product details |
| Products | POST / PUT / DELETE | `/api/products` | Manage products (Vendor) |
| Categories | GET | `/api/categories/getall` | List categories |
| Categories | POST / PUT / DELETE | `/api/categories/...` | Manage categories |
| Cart | GET | `/api/cart/getactive` | Customer's active cart |
| Cart | POST | `/api/cart/ADDitems` | Add an item to the cart |
| Cart | DELETE | `/api/cart/clear` | Clear the cart |
| Orders | POST | `/api/orders/checkout` | Create an order from the cart |
| Orders | PUT | `/api/orders/{id}/status` | Update order status |
| Orders | GET | `/api/orders/getcustomer` | Customer's orders |
| Orders | GET | `/api/orders/getvendor` | Vendor's order items |

---

## 🗃️ Database

Main entities (all inherit from `BaseEntity`, which provides `Id`, `CreatedAt`, `UpdatedAt`, and `IsDeleted`):

- `ApplicationUser` / `ApplicationRole` — users and roles (Identity).
- `Category` → has many `Product`.
- `Product` — name, description, price, image, stock, vendor, plus a `RowVersion` column for concurrency protection.
- `ShoppingCart` + `CartItem` — the customer's cart and its items.
- `Order` + `OrderItem` — the order and its items, with `OrderStatus`.
- `RefreshToken` — renewable tokens.

Migrations live in `MarketHub.Infrastructure/Migrations`:
1. `InitialCreate` — core tables.
2. `AddSprint3CartAndOrder` — cart and orders.
3. `AddSoftDeleteColumn` — soft delete support.

---

## 🚀 Running Locally

### Prerequisites
- .NET 10 SDK
- SQL Server (LocalDB or full)

### Steps

```bash
# 1) Restore packages
dotnet restore

# 2) Update the connection string in:
#    MarketHub.Api/appsettings.json  ← ConnectionStrings:DefaultConnection

# 3) Create the database from migrations
dotnet ef database update --project MarketHub.Infrastructure --startup-project MarketHub.Api

# 4) Run the project
dotnet run --project MarketHub.Api
```

### UIs once running
- **Swagger UI:** `https://localhost:<port>/swagger`

### Key settings in `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=MarketHub;..."
  },
  "JwtSettings": {
    "Issuer": "...",
    "Audience": "...",
    "Secret": "<a long secret key>"
  },
  "AdminSettings": {
    "Email": "admin@markethub.com",
    "Password": "Admin@12345"
  }
}
```

> ⚠️ **Security note:** never put a real `Secret` or passwords in this file for production — use User Secrets or Environment Variables instead.

---

## 📁 Application Layer Structure (CQRS Pattern)

```
MarketHub.Application/
├── Authentication/   → Login / Register / Response
├── Products/         → Commands + Queries + DTOs
├── Categories/       → Commands + Queries + DTOs
├── Cart/             → Commands + Queries + DTOs
├── Orders/           → Commands + Queries + DTOs
├── Common/Behaviors/ → Pipeline Behaviors (e.g. Validation Behavior)
├── Common/Models/    → Shared models (e.g. PagedResult)
└── Interface/        → Repository and service interfaces (IUnitOfWork, IJwtProvider, ...)
```

Every request flows through:
**Controller → Command/Query (MediatR) → Validation (FluentValidation) → Handler → Repository → Database**
