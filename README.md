# BookStore

Interview-ready **.NET 10** online bookstore: JWT roles, catalog, cart, checkout with shipping/payment, reviews, and inventory alerts.

## Stack

- ASP.NET Core Web API + EF Core SQLite
- Clean Architecture (Domain / Application / Infrastructure / Api / Web)
- Blazor Server UI
- BCrypt password hashing + JWT with Customer/Admin roles

## Features

- Register / login (Customer by default)
- Browse/search books + reviews
- Cart add/update/remove
- Checkout with shipping address + simulated card payment
- Demo receipt HTML files under API `App_Data/receipts`
- Owner-scoped order history (shipping, payment last4, receipt flag)
- Admin catalog management + low-stock inventory alerts (threshold ≤ 5)
- Seeded admin + sample books

## Run

Terminal 1:
```bash
cd src/BookStore.Api
dotnet run --launch-profile http
```
- API: http://localhost:5300
- Swagger: http://localhost:5300/swagger

Terminal 2:
```bash
cd src/BookStore.Web
dotnet run --launch-profile http
```
- UI: http://localhost:5301

> After schema changes, delete `src/BookStore.Api/bookstore.db` so SQLite recreates and reseeds.

## Seeded admin

- Email: `admin@bookstore.local`
- Password: `Admin123!`

## Demo payment

- Success: any valid-looking card (e.g. `4242 4242 4242 4242`), future expiry, CVC `123`
- Decline: card number ending in `0000`

## Tests

```bash
dotnet test
```

## Demo script

1. Browse catalog → register → add to cart → **Checkout** (shipping + card) → Orders (receipt sent).
2. Open a book → post a review while signed in.
3. Sign in as admin → lower stock to ≤ 5 (or checkout until low) → **Alerts** → acknowledge.
4. Explain JWT roles, owner-scoped orders, and simulated payment/receipt design.
