# BookStore

**.NET 10** online bookstore: catalog, cart, checkout with shipping and payment, reviews, order history, and admin inventory alerts.

## Stack

- Clean Architecture: Domain / Application / Infrastructure / Api / Web
- ASP.NET Core Web API + EF Core SQLite
- JWT auth with Customer / Admin roles + BCrypt
- Blazor Server UI

## Features

- Register / login (Customer by default)
- Browse and search books; post reviews when signed in
- Cart: add, update quantity, remove
- Checkout with shipping address + simulated card payment
- Demo receipt HTML files under API `App_Data/receipts` (no SMTP)
- Owner-scoped order history (shipping, card last4, receipt flag)
- Admin catalog management
- Low-stock inventory alerts (threshold ≤ 5) with acknowledge

## Run locally

### 1) API

```bash
cd src/BookStore.Api
dotnet run --launch-profile http
```

- API: http://localhost:5300
- Swagger: http://localhost:5300/swagger

### 2) Web UI

```bash
cd src/BookStore.Web
dotnet run --launch-profile http
```

- UI: http://localhost:5301

> After schema changes, delete `src/BookStore.Api/bookstore.db` so SQLite recreates and reseeds.

## Seeded admin

| | |
|---|---|
| Email | `admin@bookstore.local` |
| Password | `Admin123!` |

## Demo payment

- **Success:** any valid-looking card (e.g. `4242 4242 4242 4242`), future expiry, CVC `123`
- **Decline:** card number ending in `0000`

## Tests

```bash
dotnet test
```

## Security

- Passwords hashed with BCrypt
- JWT roles gate customer vs admin endpoints
- Orders and cart are owner-scoped
- Payment is simulated for local demos (no real card processor)
