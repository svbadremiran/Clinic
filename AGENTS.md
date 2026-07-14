# Developer Guide for AI Agents: DairyFlow

Welcome to the `DairyFlow` codebase. This document is the primary entry point for AI coding agents to understand the workspace structure, architectural patterns, and development guidelines of this project.

> [!IMPORTANT]
> **CRITICAL RULE FOR AGENTS**:
> Whenever you implement a new feature, modify existing services, introduce refactorings, or make breaking changes, you **must** update the corresponding documentation files in the `docs/ai/` folder and this `AGENTS.md` file. Keeping documentation in sync with code is mandatory. also if a domain model added, changed or removed during implementation you must update `docs/mermaid_er_diagram.mmd` file.

---

## 1. Documentation Map

To understand the project and build features correctly, refer to the following documents in the `docs/ai/` directory:

| Document | Purpose |
| :--- | :--- |
| **[Architecture Guide](file:///docs/ai/ARCHITECTURE.md)** | Explains the Clean Architecture layers, project relations, DDD boundaries, and query specification patterns. |
| **[Development Guide](file:///docs/ai/DEVELOPMENT_GUIDE.md)** | Step-by-step walkthrough for adding a new business feature/aggregate from scratch. |
| **[Service Architecture](file:///docs/ai/SERVICE_ARCHITECTURE.md)** | Covers Dependency Injection auto-scanning, client-server polymorphism, and exception/error handling. |
| **[Tools & CLI Guide](file:///docs/ai/TOOLS.md)** | Standard dotnet commands, EF migrations, build, and test execution details. |
| **[Agent Guidelines & Skills](file:///docs/ai/SKILLS.md)** | Coding style guidelines, rules for aggregates, styling patterns, and best practices. |
| **[Domain Knowledge](file:///docs/ai/DOMAIN_KNOWLEDGE.md)** | Glossary of ubiquitous terms, unified roles system (global vs store-scoped), and multi-tenant workflows. |

---

## 2. Solution Structure at a Glance

This repository is built as a modern, clean-architecture template for .NET 10 Blazor Web Apps, using the XML-based `.slnx` solution configuration.

```
DairyFlow/
├── DairyFlow.slnx                 # XML-based solution configuration
├── docs/
│   └── ai/                            # Detailed AI guidance and architecture logs
│       ├── ARCHITECTURE.md
│       ├── DEVELOPMENT_GUIDE.md
│       ├── DOMAIN_KNOWLEDGE.md
│       ├── SERVICE_ARCHITECTURE.md
│       ├── SKILLS.md
│       └── TOOLS.md
├── src/
│   ├── Core/
│   │   ├── DairyFlow.Domain/          # Core Domain entities, aggregates, and Identity model
│   │   └── DairyFlow.Infrastructure/  # EF Core Context, migrations, and identity configurations
│   ├── Server/
│   │   ├── DairyFlow.Application/     # Use case orchestrators, mappers, and store contexts
│   │   └── DairyFlow.Server/          # Server API Controllers, Program.cs, and cookies
│   ├── Client/
│   │   └── DairyFlow.Client/          # Blazor WASM views, store context sync, and UI
│   ├── Shared/
│   │   └── DairyFlow.Shared/          # Shared interfaces, contracts, DTOs, and IStoreContext
│   └── Sdk/                               # Shared base models and helper utilities
└── AGENTS.md                              # This main guide
```

---

## 3. Identity & Multi-Tenancy Architecture

The application implements a custom multi-tenancy data isolation and unified security role system:

### Identity in Domain
ASP.NET Identity models (`AppUser`, `AppRole`, etc.) reside within `DairyFlow.Domain/Identity/`. This allows identity models to have knowledge of the store context.

### Unified Role Assignments
All roles (`Administrators`, `Owners`, etc.) are mapped in a single `UserRoles` table (represented by `AppUserRole`).
* **Global Assignment:** `StoreId` is `null` (e.g. `Administrators`).
* **Tenant-Scoped Assignment:** `StoreId` points to a store (e.g. `Owner` of Store A).

### Tenant Data Isolation
* All tenant-scoped entities (e.g., `Customer`, `Product`, `Payment`) implement `IMultiTenant`.
* `AppDbContext` automatically registers a global query filter using `IStoreContext` to dynamically isolate database queries per request.
* Active store context is propagated automatically via the `ActiveStoreId` cookie.

### Customer Registration & Opening Balance Initialization
During customer registration, the user can capture an initial starting balance:
* **UI Controls:** An absolute amount input coupled with a dynamic Creditor/Debtor toggle button.
* **Accounting Logic:** Toggling as a Creditor (طلبکار) results in a positive initial balance (store owes customer), whereas Debtor (بدهکار) results in a negative initial balance (customer owes store).
* **Database Records:** If non-zero, a `CustomerTransaction` (Opening Balance category with `PurchaseEntryId = null` and `PaymentId = null`) is recorded using the current local time (`DateTime.Now`) and description `"مانده اولیه ثبت شده در زمان ثبت نام مشتری."`.

### Password Recovery (Forgot Password)
The application includes a stateless, multi-step password recovery feature in static Server-Side Rendering (SSR) mode:
* **Route:** `/Account/ForgotPassword` (accessible from the login page, mapped to `ClientRoutes.Accounts.ForgotPassword`).
* **Workflow:**
  1. **Phone Entry:** User provides their mobile number. The system verifies the user exists and calls `UserManager.GenerateTwoFactorTokenAsync` to generate a 6-digit OTP code, sending it to the user's phone via `ISmsSender`.
  2. **OTP Verification:** User inputs the 6-digit code. The code is validated against the ASP.NET Identity phone token provider using `UserManager.VerifyTwoFactorTokenAsync`.
  3. **Password Reset:** Upon successful verification, the user inputs and confirms a new password, which is set using `IAccountService.SetPasswordAsync` (which generates a reset token internally and resets the password).

### Inventory Management & Store Setup Wizard
* **Store Setup Wizard:** When an owner or administrator logs in to a store with 0 products, the home page redirects them to the `/store-setup` wizard (using `EmptyBoxLayout` layout). This wizard allows adding starting products, prices, and starting stock levels.
* **Opening Stock:** Starting stock levels from the wizard are saved purely as `OpeningStock` adjustments without financial debt, affecting real-time stock levels.
* **Stock Adjustments:** Users can record `Waste` (waste/spoiled products), `Breakage`, `Expired` (all requiring negative quantities), or `InventoryCorrection` (allowing positive/negative reconciliation) entries.
* **Real-time Stock Calculation:** The system calculates real-time stock levels using the formula `Purchases + Adjustments - Sales` (meaning sum of `PurchaseEntry` quantities plus sum of `InventoryAdjustment` quantities minus sum of `SaleEntry` quantities per product).

### Sales to Retail Customers
* **Path A (Anonymous Daily Cash Sales):** The sale is considered cash-in-hand, decreases physical product stock, and generates no financial ledger transaction.
* **Path B (Credit Sales to Specific Customer):** The sale is made to a registered customer. It decreases physical product stock and automatically records a `CustomerTransaction` in the central ledger with a **negative (-)** amount representing the customer's debt.
* **Sell-Price Engine:** Selling price resolves automatically using the product's price history for the selected sale date. If no price is defined, a manual price override is required and a UI warning is presented.

### Invoicing & Finalization (Workflow 06)
* **Invoice Generation:** Users can generate detailed financial statements (Invoices) for specific customers within a custom start and end date range.
* **Locking & Double-Invoicing Prevention:** The system checks if a `Finalized` invoice already exists for the customer that overlaps with the requested date range. If an overlap is found, the generation is blocked.
* **Previous Balance Calculation:**
  - If a previous finalized invoice exists for the customer: the `FinalBalance` from the last invoice before `StartDate` is used, adding the sum of any non-reversed ledger transactions in the gap before the new `StartDate`.
  - If no previous finalized invoice exists: it is computed as the sum of all non-reversed customer transactions before the `StartDate`.
* **Immutability & Cancellation:** Once created, an invoice and its details serve as an immutable snapshot. If errors are found, the user must mark the invoice as `Cancelled` (Voided) which releases the locked date range, enabling operational corrections and subsequent regeneration of a new invoice.
* **Transaction Reversal & Invoice Filtering:**
  - When payments, sale entries, or purchase entries are modified or deleted, their corresponding `CustomerTransaction` is marked `IsReversed = true` and a new balancing reversal transaction (amount with opposite sign) is created.
  - Reversal descriptions in the ledger use a clean Persian format referring to the original transaction date (e.g., `برگشت تراکنش بابت ویرایش ثبت فروش مورخ yyyy/MM/dd`) instead of using internal database GUIDs.
  - To prevent invoice clutter and calculation discrepancies, **both** the original reversed transaction AND its balancing reversal transaction are excluded from invoice generation, previews, and balance calculations. This is done by querying transactions where `IsReversed == false` and which are not referenced as a `ReversalTransactionId` by any other transaction.

---

## 4. Getting Started CLI Commands

Use the following commands to restore, compile the project:

- **Restore NuGet Packages**:
  ```powershell
  dotnet restore
  ```
- **Build Solution**:
  ```powershell
  dotnet build DairyFlow.slnx
  ```