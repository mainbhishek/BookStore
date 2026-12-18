# BookStore - Demo walkthrough

Local URLs: **UI** http://localhost:5301 · **API/Swagger** http://localhost:5300/swagger

Screenshots live in [`docs/demo/`](demo/).

Seeded admin: `admin@bookstore.local` / `Admin123!`

---

## 1. Landing

Home page: brand, catalog + secure checkout pitch, CTAs to browse or register.

![Home](demo/01-home.png)

## 2. Catalog

Browse seeded titles with search, stock badges, and add-to-cart.

![Catalog](demo/02-catalog.png)

## 3. Register

Create a customer account (BCrypt + JWT). Admins use the seeded account above.

![Register](demo/03-register.png)

## 4. Book details

ISBN, price, stock, add to cart. Entry point into reviews.

![Book details](demo/04-book-details.png)

## 5. Cart

JWT-protected cart with quantity controls and checkout CTA.

![Cart](demo/05-cart.png)

## 6. Checkout

Shipping address + demo card payment. Cards ending in `0000` are declined; `4242...` succeeds.

![Checkout](demo/06-checkout.png)

## 7. Orders

Paid order with shipping summary, masked card, payment ref, and "Receipt sent" (demo file under API `App_Data`).

![Orders](demo/07-orders.png)

## 8. Reviews

Authenticated users post ratings/comments on a book; list refreshes after submit.

![Reviews](demo/08-book-reviews.png)

## 9. Admin catalog

Admin role only: create / edit / delete books and manage stock.

![Admin books](demo/09-admin-books.png)

## 10. Inventory alerts

Open alerts when stock falls to 5 or below (Clean Code at stock 2 after checkout). Acknowledge from this screen.

![Admin alerts](demo/10-admin-alerts.png)

## 11. API (Swagger)

JWT-secured Auth, Books, Cart, Orders, Reviews, InventoryAlerts endpoints.

![Swagger](demo/11-swagger.png)

---

### Demo script (spoken)

1. Land -> Catalog -> open a book -> Add to cart (or Register first if signed out).
2. Cart -> Checkout -> fill shipping -> pay with `4242...` -> show Orders + receipt hint.
3. Back on the book -> post a review.
4. Sign out -> sign in as admin -> Admin catalog -> Alerts (low stock from the purchase).
5. Swagger -> Authorize with JWT -> show Cart / Orders / admin alerts.