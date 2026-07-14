# Domain Knowledge Guide: DairyFlow

This document captures the business rules, ubiquitous language, terminology, invariants, security policies, and workflows of the `DairyFlow` multi-tenant platform.

---

## 1. Glossary & Ubiquitous Language

| Term | Definition | Code Symbol |
| :--- | :--- | :--- |
| **Store (Tenant)** | A dairy store, creamery, or business unit operating on the platform. It defines the tenant boundary for data isolation. | `Store` |
| **Global User** | An identity registered in the platform (with a phone number and credentials) that can participate in multiple stores under different roles. | `AppUser` |
| **Store Member** | A user who is associated with a specific store in a staff or ownership capacity. | `AppUserRole` (where `StoreId != null`) |
| **Customer (Farmer)** | A store-specific supplier or buyer (such as a farmer delivering raw milk). Every customer has a required phone number and is automatically linked to a global `AppUser`. | `Customer` |
| **Payment** | A store-specific financial payment transaction representing cash, card, bank transfer, or cheque payments received from a customer. | `Payment` |
| **Ledger (Transaction)** | A record of a financial transaction (debit from raw milk deliveries, credit from payments) affecting a customer's balance. | `CustomerTransaction` |

---

## 2. Security Roles & Authorization

The system implements a **unified hybrid role model** where roles are defined globally in `AspNetRoles` but can be assigned in two scopes via the `UserRoles` (`AppUserRole`) join table:

### A. Global Scope (`StoreId == null`)
* **`Administrators` (SuperAdmin):** Platform-level manager.
  * Can create stores, view global platform statistics, and register store owners.
  * **Bypass Policy:** The authorization pipeline automatically grants platform admins access to all store-specific dashboards without writing individual store role records in the database.

### B. Store-Scoped Scope (`StoreId != null`)
* **`Owner`:** Complete control over a specific store (manage staff, view financials, define products, register customers).
* **`Manager`:** Full operational access to a store (cannot delete the store or edit owner settings).
* **`Employee`:** Can register deliveries, payments, and view customer logs.
* **`Customer`:** Read-only access to view their own raw milk deliveries, prices, and account balance for that store.

---

## 3. Core Business Invariants & Workflows

### A. Tenant Data Isolation (`IMultiTenant`)
* **Invariant:** Under no circumstances should data from one Store leak to users or staff of another Store.
* **Implementation:** All tenant-specific entities implement the `IMultiTenant` interface. The EF Core DbContext (`AppDbContext`) automatically applies a Global Query Filter `x => x.StoreId == activeStoreId` to all queries, evaluated dynamically using `IStoreContext` based on the active session cookie (`ActiveStoreId`).

### B. Customer Creation & Identity Auto-Linkage
* **Invariant:** Every customer in a store must have an associated global user identity (`AppUser`) to enable customer-portal logins, and `PhoneNumber` is the unique global key.
* **Workflow:**
  1. Store Owner adds a Customer (entering FullName, PhoneNumber, and Address).
  2. The system checks `AspNetUsers` for a matching `PhoneNumber`.
  3. If **Found**, the new `Customer` record is directly linked to the existing `UserId`.
  4. If **Not Found**, a new `AppUser` is automatically created in the background using the phone number, and then linked to the `Customer` record.
  5. The `UserId` in the `Customers` table is strictly **non-nullable**.
  6. **Opening Balance Capture:** During customer registration, an optional initial balance is entered along with a type (`Creditor` or `Debtor`). If non-zero, the system automatically creates a `CustomerTransaction` (categorized as an opening balance entry with `PurchaseEntryId = null` and `PaymentId = null`) and a Persian description (`"مانده اولیه ثبت شده در زمان ثبت نام مشتری."`).

### C. Retail Customer Sales & Dynamic Stock Calculation
* **Path A (Anonymous Daily Cash Sales):** Recorded without a customer profile. Does not write to the financial ledger. Decreases physical stock levels.
* **Path B (Credit Sales to Specific Customer):** Requires a customer profile. Decreases physical stock levels and inserts a negative ledger entry (`CustomerTransaction`) to track customer indebtedness.
* **Dynamic Stock Level Formula:** Calculated as:
  `CurrentStock = Purchases + Adjustments - Sales` (sum of `PurchaseEntry` quantities + sum of `InventoryAdjustment` quantities - sum of `SaleEntry` quantities).
* **Automatic Sell-Price Resolution:** Resolves using historical selling prices configured in `ProductPrices` table for the target transaction date. Manual price entry is used as a fallback.

### D. Transaction Reversal & Invoice Filtering
* **Reversal Event:** Editing or deleting a sale, purchase, or payment transaction flags the original `CustomerTransaction` as `IsReversed = true` and generates a new balancing reversal transaction (opposite sign) for audit purposes.
* **Friendly Descriptions:** Reversal transactions are written with user-friendly Persian descriptions referencing the date of the original transaction rather than GUID IDs.
* **Invoice & Balance Filtering:** To prevent customer confusion and duplication in printed statements (Invoices), both the original reversed transaction AND the reversal transaction are filtered out of all calculations and invoice listings. This is achieved by filtering out any transaction where `IsReversed == true` or where another transaction in the database references it as `ReversalTransactionId`.

