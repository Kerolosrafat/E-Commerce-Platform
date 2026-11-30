# TechXpress - Enterprise E-Commerce Platform

TechXpress is an enterprise-grade e-commerce web application engineered for browsing, purchasing, and managing electronic devices (laptops, smartphones, audio gear, wearables, gaming displays, and accessories). 

Built with **.NET 8.0**, **ASP.NET Core MVC**, **Entity Framework Core 8.0**, **Microsoft SQL Server 2022**, **ASP.NET Core Identity**, **Stripe SDK v43+**, **Bootstrap 5.3**, and **jQuery DataTables**.

---

## 1. Solution Architecture (4-Tier / N-Tier)

TechXpress is organized into strict architectural boundaries with zero skipped layers or tight coupling:

```
TechXpress/
├── TechXpress.Domain/            # Domain Entities, Enums, Value Objects
│   ├── Entities/
│   │   ├── ApplicationUser.cs    # IdentityUser with FName, LName, Address, Role
│   │   ├── Category.cs           # Categories (1:M with Product)
│   │   ├── Product.cs            # Product catalog with Quantity, Price (decimal 18,2)
│   │   ├── Cart.cs               # User Cart persistence (1:M with CartDetails)
│   │   ├── CartDetail.cs         # Cart item lines
│   │   ├── Order.cs              # Orders (Status, TotalPrice, 1:M OrderDetails, 1:1 Delivery)
│   │   ├── OrderDetail.cs        # Order lines snapshot with unitPrice
│   │   ├── Payment.cs            # Payment records (Stripe transaction references)
│   │   ├── Delivery.cs           # Delivery tracking (1:1 with Order)
│   │   └── WebhookEventRecord.cs # Idempotency tracking table for Stripe webhooks
│   └── Enums/
│       ├── AppRoles.cs           # Admin, Customer, Delivery
│       └── OrderStatus.cs        # Pending, PaidProcessing, Cancelled, Shipped, Delivered
│
├── TechXpress.DAL/               # Data Access Layer
│   ├── Data/
│   │   └── ApplicationDbContext.cs # EF Core DbContext with Identity, constraints & indexes
│   ├── Repositories/
│   │   ├── IGenericRepository.cs & GenericRepository.cs
│   │   └── IUnitOfWork.cs & UnitOfWork.cs # ACID transaction coordination
│   ├── Migrations/               # EF Core Migrations (InitialCreate)
│   └── Seed/
│       └── DbInitializer.cs      # Seed roles, users, categories, products
│
├── TechXpress.BLL/               # Business Logic Layer
│   ├── DTOs/                     # Catalog, Cart, Order, Delivery, Stripe DTOs
│   └── Services/
│       ├── ICatalogService.cs & CatalogService.cs # Fast LINQ search (<1.5s), filter, sort
│       ├── ICartService.cs & CartService.cs       # Session & DB Cart persistence + migration
│       ├── IPaymentService.cs & PaymentService.cs # Stripe Checkout & Idempotent Webhook
│       ├── IOrderService.cs & OrderService.cs     # State transitions & inventory restock
│       └── IDeliveryService.cs & DeliveryService.cs # Dispatch & courier delivery updates
│
├── TechXpress.Web/               # Presentation Layer (MVC)
│   ├── Controllers/
│   │   ├── HomeController.cs     # Storefront landing, featured tech items
│   │   ├── CatalogController.cs  # Dynamic search, category/price filters, details
│   │   ├── CartController.cs     # Live AJAX shopping cart, quantity stepper
│   │   ├── CheckoutController.cs # Pre-filled shipping form, Stripe redirect & confirmation
│   │   ├── StripeWebhookController.cs # Asynchronous webhook endpoint (/api/webhook/stripe)
│   │   ├── AccountController.cs  # Register, Login, Profile, My Orders, Live Tracking
│   │   ├── AdminController.cs    # Admin Dashboard, Products, Categories, Orders DataTables
│   │   └── DeliveryController.cs # Logistics Dispatch portal & tracking updates
│   ├── ViewModels/               # ViewModels with data annotations
│   ├── Views/                    # Responsive Bootstrap 5 Razor Views
│   └── wwwroot/                  # CSS theme, JS autocomplete, product images
│
└── TechXpress.Tests/             # Unit & Integration Tests (xUnit, Moq, EF Core InMemory)
    ├── CartCalculationTests.cs    # Subtotal, tax, free shipping threshold verification
    ├── CatalogSearchTests.cs      # Dynamic search, category filter, price sorting
    ├── OrderStateTransitionTests.cs # State machine & inventory restocking validation
    └── WebhookIdempotencyTests.cs # Stripe webhook duplicate replay prevention
```

---

## 2. Seed Data & Pre-Configured Accounts

When the application starts, `DbInitializer.SeedAsync()` executes automated migrations and populates default credentials:

| Role | Email | Password | Purpose |
|---|---|---|---|
| **Admin** | `admin@techxpress.com` | `Admin@123` | Full CRUD on Products, Categories, Orders |
| **Customer** | `customer@techxpress.com` | `Customer@123` | Browsing, Cart, Checkout, Order Tracking |
| **Delivery** | `delivery@techxpress.com` | `Delivery@123` | Logistics Dispatch queue, Courier status updates |

*Tip: On the Sign In page (`/Account/Login`), one-click demo pills are available to quickly populate credentials.*

---

## 3. Getting Started & Running Locally

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher
- Microsoft SQL Server 2022 or SQL Server LocalDB (`(localdb)\mssqllocaldb`)

### Step-by-Step Run
1. **Clone or Navigate to the project directory**:
   ```bash
   cd "d:\Programming\Depi Full stack .Net\Final_project"
   ```

2. **Restore NuGet Packages**:
   ```bash
   dotnet restore
   ```

3. **Apply Database Migrations**:
   ```bash
   dotnet ef database update --project TechXpress.DAL --startup-project TechXpress.Web
   ```

4. **Run Unit and Integration Tests**:
   ```bash
   dotnet test
   ```

5. **Start the Web Application**:
   ```bash
   dotnet run --project TechXpress.Web
   ```

6. Open your browser and navigate to `http://localhost:5000` (or `https://localhost:5001`).

---

## 4. Stripe Integration & Webhook Configuration

### Configuration (`appsettings.json`)
```json
"StripeSettings": {
  "PublishableKey": "pk_test_...",
  "SecretKey": "sk_test_...",
  "WebhookSecret": "whsec_...",
  "Currency": "usd"
}
```

### Local Testing / Fallback Mode
If live Stripe keys are not configured or are placeholder keys, TechXpress automatically falls back to safe local mock payment sessions, creating mock transaction records and testing the full order life cycle without errors.

### Live Stripe Webhook Testing
1. Download the [Stripe CLI](https://stripe.com/docs/stripe-cli).
2. Forward events to the local endpoint:
   ```bash
   stripe listen --forward-to localhost:5000/api/webhook/stripe
   ```
3. Copy the printed webhook signing secret (`whsec_...`) into `appsettings.json` under `StripeSettings:WebhookSecret`.
4. Trigger a test event:
   ```bash
   stripe trigger checkout.session.completed
   ```

---

## 5. Deployment Guide (Azure App Service / Somee IIS)

### Production Build & Release Migration
1. Apply the release migrations to the production SQL Server database:
   ```bash
   dotnet ef database update --project TechXpress.DAL --startup-project TechXpress.Web --configuration Release --connection "Your_Production_SQL_Connection_String"
   ```

2. Publish the web project:
   ```bash
   dotnet publish TechXpress.Web/TechXpress.Web.csproj -c Release -o ./publish
   ```

3. In your Azure App Service Configuration or Somee IIS Web.config:
   - Set environment variable `ConnectionStrings__DefaultConnection`
   - Set environment variable `StripeSettings__PublishableKey`
   - Set environment variable `StripeSettings__SecretKey`
   - Set environment variable `StripeSettings__WebhookSecret`
   - Enforce HTTPS and TLS 1.3
