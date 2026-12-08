# Bookito

Bookito is a bookstore e-commerce web application built with ASP.NET Core MVC on .NET 8, split into four layers (Domain, Data Access, Business Logic, Web) plus a test project. It ships a seeded catalogue of 112 titles in 8 categories, a cart that works before sign-in, Stripe Checkout payments with a verified and idempotent webhook, and separate admin and delivery portals behind role-based access.

Graduation project. All catalogue content, prices and patron figures are demo data.

## Contents

- [Features by role](#features-by-role)
- [Tech stack](#tech-stack)
- [Solution structure](#solution-structure)
- [Database](#database)
- [Payments](#payments)
- [Running it locally on Windows](#running-it-locally-on-windows)
- [Demo accounts](#demo-accounts)
- [Tests](#tests)
- [Project structure](#project-structure)

## Features by role

### Guest (not signed in)

- Home page with a featured title, the 8 category tiles, a bestsellers row, an Arabic literature section, signed editions and recommendations.
- Catalogue at `/Books` (also `/Catalog`): keyword search across title, author, ISBN and description; filters for category, language (English or Arabic), binding format and price range; sorting by price, rating, title, newest or featured; 9 books per page.
- Live search suggestions from the navigation bar (`/Catalog/LiveSearch`).
- Book details page with stock, related titles from the same category, add to bag and save to wishlist.
- Cart kept in the session: add, change quantity, remove, clear. Stock limits are checked on every change. Shipping is free over £40, otherwise £4.50, and 8% tax is added to the subtotal. Two demo voucher codes are wired in the cart: `BOOKITO10` (10% off) and `PATRON5` (£5 off). An optional complimentary bookmark can be toggled.
- Wishlist kept in the session, with a counter in the navigation bar.
- Register and sign in. On registration or sign-in, the guest cart and wishlist are merged into the account.

### Customer (signed in)

- Everything above, stored in the database instead of the session.
- Checkout form pre-filled from the profile: name, email, phone, delivery address, one of three dispatch methods, optional notes and the bookmark toggle.
- The order is created as `Pending` and the customer is sent to Stripe Checkout. The confirmation page re-checks the payment with Stripe before it confirms the order, deducts stock, records the payment, creates the delivery record with a tracking number and empties the bag.
- Order history and order details with payment and delivery status (`/Account/MyOrders`).
- Profile page: name, phone, address, reading locale and annual reading goal, plus saved-book count, recent orders and tracking for the active shipment.

### Administrator

- Dashboard: revenue from paid, shipped and delivered orders, order and product counts, low-stock list (10 copies or fewer) and recent orders.
- Create, edit and delete books, including image upload into `wwwroot/images/books`.
- Create, edit and delete categories, with a guard that refuses to delete a category that still holds books.
- Order list and order details, with status changes validated against the allowed transitions.
- Access to the delivery portal as well.

### Delivery courier

- Delivery queue with counts for pending, shipped and delivered, filterable by status.
- Update a delivery: status, tracking number, notes, delivery date and assigned agent. The order status follows the delivery status.
- One-click dispatch and one-click delivered actions.

## Tech stack

| Area | Technology | Version |
| --- | --- | --- |
| Runtime | .NET | 8.0 (`net8.0`) |
| Web | ASP.NET Core MVC with Razor views | 8.0 |
| Data access | Entity Framework Core, SQL Server provider | 8.0.11 |
| Authentication | ASP.NET Core Identity with EF Core stores and roles | 8.0.11 |
| Database | Microsoft SQL Server (LocalDB by default; Express and full editions work) | any edition EF Core 8 supports |
| Payments | Stripe.net | 43.23.0 |
| Tests | xUnit, Moq, EF Core InMemory, coverlet collector, Microsoft.NET.Test.Sdk | 2.5.3, 4.20.70, 8.0.11, 6.0.0, 17.8.0 |
| UI | Bootstrap, Bootstrap Icons, jQuery, DataTables (all loaded from CDN) | 5.3.3, 1.11.3, 3.7.1, 1.13.7 |
| Fonts | Inter, Playfair Display, JetBrains Mono (Google Fonts) | current |

The site needs an internet connection for its first paint, because the CSS and JavaScript above come from CDNs rather than `wwwroot/lib`.

## Solution structure

| Project | Holds | References |
| --- | --- | --- |
| `Bookito.Domain` | Entities and enums. No EF Core logic. | Identity EF Core package only |
| `Bookito.DAL` | `ApplicationDbContext`, generic repository, unit of work with transactions, migrations, seed data | Domain |
| `Bookito.BLL` | DTOs and the service layer: catalogue, cart, wishlist, orders, payments, deliveries | Domain, DAL, Stripe.net |
| `Bookito.Web` | Controllers, view models, Razor views, `wwwroot`, `Program.cs`, configuration | Domain, DAL, BLL |
| `Bookito.Tests` | xUnit tests for cart maths, catalogue queries, order state, webhook idempotency, wishlist and payment URLs | Domain, DAL, BLL, Web |

Dependency injection is wired in `Program.cs`: `IUnitOfWork` and the six services are registered as scoped, and controllers only talk to interfaces.

## Database

### Entities

| Entity | Table | Purpose |
| --- | --- | --- |
| `ApplicationUser` | `AspNetUsers` | Identity user plus first and last name, address, role, reading locale, patron tier, credit balance, reward points and reading goal |
| `Category` | `Categories` | Aisle with name, slug, description and icon class |
| `Product` | `Product` | Book: title, author, translator, publisher, binding, ISBN, language, year, pages, rating, review count, badge, description, quotes, signed flag, featured flag, price, stock, image |
| `Cart` | `Cart` | One persistent bag per user |
| `CartDetail` | `CartDetails` | Book and quantity inside a bag |
| `Wishlist` | `Wishlists` | Saved-books list per user |
| `WishlistItem` | `WishlistItems` | Saved book with note and date added |
| `Order` | `Order` | Order header: status, total, customer and shipping snapshot, Stripe session and payment intent ids |
| `OrderDetail` | `OrderDetails` | Order line with unit price snapshot and line status |
| `Payment` | `Payment` | Payment attempt per order: method, amount, transaction id, status |
| `Delivery` | `Delivery` | Shipping record, one per order, with tracking number, notes and assigned agent |
| `WebhookEventRecord` | `WebhookEvents` | Processed Stripe event ids, used for idempotency |

### Key relationships

- `Category` to `Product`: one to many, delete restricted.
- `ApplicationUser` to `Cart`, `Wishlist` and `Order`: one to many. Carts and wishlists cascade on user delete; orders are restricted so order history cannot be removed by accident.
- `Cart` to `CartDetail`: one to many, cascade. `CartDetail` to `Product`: restricted.
- `Wishlist` to `WishlistItem`: one to many, cascade. `WishlistItem` to `Product`: cascade.
- `Order` to `OrderDetail` and `Payment`: one to many, cascade. `OrderDetail` to `Product`: restricted.
- `Order` to `Delivery`: one to one, enforced with a unique index on `Delivery.OrderId`, cascade.
- `WebhookEvents.EventId` has a unique index, which is what makes webhook replay safe.

Notable indexes: `Product` on name, author, category, price, featured and language; `Order` on user, status, order date and Stripe session id; `Categories` on name and slug; `Delivery` on status.

### Migrations

| Migration | What it does |
| --- | --- |
| `20261121202925_BookitoInitialCreate` | Creates the Identity tables and `Categories`, `Product`, `Cart`, `CartDetails`, `Wishlists`, `WishlistItems`, `Order`, `OrderDetails`, `Payment`, `Delivery` and `WebhookEvents`, with keys, foreign keys and indexes |
| `20261126162038_AddCategorySlugAndProductLanguage` | Adds `Product.Language` (default `English`), `Product.PublicationYear` and `Categories.Slug`, plus indexes on both new columns |

Migrations are applied automatically at startup: `DbInitializer.SeedAsync` calls `context.Database.MigrateAsync()` before it seeds anything, so a fresh clone only needs a reachable SQL Server instance.

### Seeding

Each step checks before it inserts, so restarting the app does not duplicate data.

1. Applies pending migrations.
2. Creates the `Admin`, `Customer` and `Delivery` roles.
3. Creates the three demo users listed further down.
4. Inserts the 8 categories with slugs, descriptions and icon classes.
5. Inserts 112 books across the 8 categories. The catalogue lives in `BookCatalogSeedData`, split over three partial files.
6. Rewrites any product image URL that is empty or points at a remote host so it resolves to a local file in `wwwroot/images/books`.
7. Gives the demo customer a wishlist of five titles and one shipped order with a payment and a delivery record.

Ratings, review counts, patron tiers, credit balances and reading figures are static demo values stored on the entities. There is no review module and no loyalty logic behind them.

## Payments

### Configuration

```json
"StripeSettings": {
  "PublishableKey": "pk_test_...",
  "SecretKey": "sk_test_...",
  "WebhookSecret": "whsec_...",
  "Currency": "gbp"
}
```

`Program.cs` reads the `StripeSettings` section and falls back to a `Stripe` section if the first is missing or has no secret key. The committed values are placeholders. Put real test keys in user secrets (the web project already has a `UserSecretsId`) or in environment variables, not in the repository.

`PaymentService.IsRealStripeConfigured` is true only when both keys are present, neither contains the word `placeholder`, and they start with `sk_test_` or `sk_live_` and `pk_test_` or `pk_live_`.

### Checkout with real keys

1. `Checkout/ProcessCheckout` validates the form and creates the order in `Pending`, with a price snapshot per line. `OrderService.CreateOrderFromCartAsync` checks stock before it writes anything.
2. `PaymentService.CreateCheckoutSessionAsync` builds a Checkout Session: payment mode, card only, one line per book at its unit price, plus a single `Archival Courier & Handling` line for the difference between the item total and the order total (shipping and tax). The order id goes into `ClientReferenceId` and into metadata as `OrderId` and `UserId`.
3. The session id is stored on the order and the customer is redirected to Stripe.
4. Success and cancel URLs point back to `/Checkout/Success?orderId=...&session_id={CHECKOUT_SESSION_ID}` and `/Checkout/Cancel?orderId=...`.

### Webhook and idempotency

Endpoint: `POST /api/webhook/stripe`, handled by `StripeWebhookController`.

- The raw request body and the `Stripe-Signature` header are passed to `EventUtility.ConstructEvent` with the configured webhook secret. If no secret is configured the payload is parsed without signature verification, which is meant for local development only. If verification throws, the handler falls back to reading the event `id` and `type` so hand-written test payloads still work.
- Every processed event id is written to `WebhookEvents`, which has a unique index on `EventId`. A repeated delivery returns 200 with an "already processed" message and changes nothing.
- `checkout.session.completed` resolves the order from metadata `OrderId`, then `ClientReferenceId`, then the stored Stripe session id, and confirms the payment: the order becomes `PaidProcessing`, stock is deducted, line statuses become `Confirmed`, a `Payment` row is written as `Succeeded`, a `Delivery` row is created with tracking number `BK-yyyyMMdd-#####`, and the customer's cart is emptied. All of it runs inside one database transaction that rolls back on failure.
- `payment_intent.payment_failed` moves an order that is still `Pending` to `Cancelled`.
- A failed handler returns 400 so Stripe retries the delivery.

The confirmation page and the webhook both call the same `ConfirmOrderPaymentManuallyAsync`, which returns early if the order is already `PaidProcessing`. Opening the success page after a webhook has landed therefore cannot deduct stock twice.

### Mock fallback without keys

With the placeholder keys committed in `appsettings.json`, `CreateCheckoutSessionAsync` never calls Stripe. It generates a `mock_cs_<guid>` session id, stores it on the order and returns a success URL that already carries the id, so the customer goes straight to the confirmation page. The confirmation page treats any `mock_cs_` id as paid and confirms the order with method `Stripe-Mock`, which means the full order lifecycle (stock deduction, payment row, delivery row, cart clearing) can be exercised offline. A warning is logged on every mock checkout.

### Testing the real flow locally

```bash
stripe login
stripe listen --forward-to https://localhost:5001/api/webhook/stripe
```

Copy the `whsec_...` value the CLI prints into `StripeSettings:WebhookSecret`, then:

```bash
stripe trigger checkout.session.completed
```

## Running it locally on Windows

### Prerequisites

| Requirement | Notes |
| --- | --- |
| Visual Studio 2022 (17.x) | Install the "ASP.NET and web development" workload |
| .NET 8 SDK | Included with the workload above; needed separately if you use the CLI |
| SQL Server Express, LocalDB or a full SQL Server instance | The default connection string expects LocalDB |
| Stripe CLI | Optional, only for testing the webhook |

### Steps

1. Clone the repository.

   ```bash
   git clone https://github.com/Kerolosrafat/E-Commerce-Platform.git
   ```

2. Open `Bookito.sln` in Visual Studio.

3. Change the connection string. `Bookito.Web/appsettings.json` ships with the LocalDB default, which only works on a machine that has LocalDB installed:

   ```
   Server=(localdb)\mssqllocaldb;Database=BookitoDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
   ```

   If LocalDB is not installed, which is normal on a machine with only SQL Server Express, replace it with your own instance. For a default Express install:

   ```
   Server=.\SQLEXPRESS;Database=BookitoDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
   ```

   If the database does not exist yet, the app creates it on first run.

4. Set `Bookito.Web` as the startup project and press F5. Migrations run and the catalogue and demo accounts are seeded during startup, so there is no manual database step.

5. Browse to `https://localhost:5001` or `http://localhost:5000`. `launchSettings.json` also exposes ports 7255 and 5064.

6. Sign in with one of the demo accounts below.

From a terminal instead of Visual Studio:

```bash
dotnet restore
dotnet run --project Bookito.Web
```

Applying migrations by hand is optional, and needs the EF Core CLI tool (`dotnet tool install --global dotnet-ef`):

```bash
dotnet ef database update --project Bookito.DAL --startup-project Bookito.Web
```

### Notes

- HTTPS redirection is enabled, so test Stripe redirects on the `https` URL.
- If the app starts with an empty catalogue, look at the console. Seeding logs an error and lets the app start instead of crashing, and a wrong connection string is the usual cause.
- Admin and delivery users are redirected to their own portals after sign-in. Everyone else lands on the storefront.

## Demo accounts

| Role | Email | Password | What it shows |
| --- | --- | --- | --- |
| Admin | `admin@bookito.com` | `Admin@123` | Dashboard, book and category management, order management, delivery portal |
| Customer | `customer@bookito.com` | `Customer@123` | Eleanor Vance, with a seeded wishlist and one shipped order that has tracking |
| Delivery | `delivery@bookito.com` | `Delivery@123` | Delivery queue containing the seeded shipment |

Passwords need 6 characters and at least one digit. These accounts are created only when they are missing, so changing a password in the database is enough to keep it.

## Tests

```bash
dotnet test
```

21 tests across 7 test classes.

| Test class | Tests | Covers |
| --- | --- | --- |
| `CartCalculationTests` | 7 | Line totals, subtotal, 8% tax, free shipping threshold, £4.50 courier fee, grand total after a discount, bookmark default |
| `CatalogSearchTests` | 4 | Keyword search, category filter, price range and price sorting, against EF Core InMemory |
| `OrderStateTransitionTests` | 3 | `Pending` to `PaidProcessing`, an invalid transition throwing, and cancelling a paid order restocking the items |
| `PaymentRedirectUrlTests` | 2 | The success URL query separator with and without existing query parameters |
| `WebhookIdempotencyTests` | 1 | A repeated Stripe event id being ignored |
| `WishlistServiceTests` | 3 | Adding, refusing a duplicate and removing a saved book |
| `BookCoverSyncTests` | 1 | A maintenance task, described below |

`BookCoverSyncTests` is not a unit test. It opens a SQL Server LocalDB connection, downloads covers from Open Library, writes SVG files into `wwwroot/images/books` and rewrites the seed `.cs` files. It needs LocalDB and internet access, and it modifies source files. Skip it for a normal run:

```bash
dotnet test --filter "FullyQualifiedName!~BookCoverSyncTests"
```

## Project structure

```
Bookito.sln
Bookito.Domain/
  Entities/            ApplicationUser, Category, Product, Cart, CartDetail,
                       Wishlist, WishlistItem, Order, OrderDetail, Payment,
                       Delivery, WebhookEventRecord
  Enums/               AppRoles, OrderStatus, DeliveryStatus
Bookito.DAL/
  Data/                ApplicationDbContext
  Repositories/        IGenericRepository, GenericRepository,
                       IUnitOfWork, UnitOfWork
  Migrations/          BookitoInitialCreate,
                       AddCategorySlugAndProductLanguage
  Seed/                DbInitializer, BookCatalogSeedData (3 partial files)
Bookito.BLL/
  DTOs/                Catalog, Cart, Wishlist, Order, Delivery, Stripe DTOs
  Services/
    Interfaces/        ICatalogService, ICartService, IWishlistService,
                       IOrderService, IPaymentService, IDeliveryService
    Implementations/   Matching service classes
Bookito.Web/
  Controllers/         Home, Catalog, Cart, Wishlist, Checkout, Account,
                       Admin, Delivery, StripeWebhook
  ViewModels/          Page and form models with validation attributes
  Views/               Account, Admin, Cart, Catalog, Checkout, Delivery,
                       Home, Shared, Wishlist
  wwwroot/             css/site.css, js/site.js, images/books, lib
  Program.cs
  appsettings.json
Bookito.Tests/
  CartCalculationTests.cs      CatalogSearchTests.cs
  OrderStateTransitionTests.cs PaymentRedirectUrlTests.cs
  WebhookIdempotencyTests.cs   WishlistServiceTests.cs
  BookCoverSyncTests.cs        SeedFileSynchronizer.cs
```
