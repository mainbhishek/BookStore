# BookStore

Interview-ready **.NET 10** online bookstore: JWT roles, catalog, cart, checkout, and order history.

## Stack

- ASP.NET Core Web API + EF Core SQLite
- Clean Architecture (Domain / Application / Infrastructure / Api / Web)
- Blazor Server UI
- BCrypt password hashing + JWT with Customer/Admin roles

## Features

- Register / login (Customer by default)
- Browse/search books
- Cart add/update/remove
- Checkout reduces stock and creates an order
- Admin catalog management
- Seeded admin + sample books

## Run

Terminal 1:
```bash
cd src/BookStore.Api
dotnet run --launch-profile https
```
- API: https://localhost:7300
- Swagger: https://localhost:7300/swagger
- HTTP: http://localhost:5300

Terminal 2:
```bash
cd src/BookStore.Web
dotnet run --launch-profile https
```
- UI: https://localhost:7301

## Seeded admin

- Email: `admin@bookstore.local`
- Password: `Admin123!`

## Tests

```bash
dotnet test
```

## Demo script

1. Open UI catalog (anonymous browse works).
2. Register a customer → add books to cart → place order → view Orders.
3. Sign in as admin → Admin → create/edit a book.
4. Explain ownership on cart/orders and role checks on mutating book endpoints.