Title: Invoicing, Finalization, and Reporting

Objective:
To generate a detailed financial invoice (Statement) for a Customer over a specific period (e.g., monthly or custom date range). The invoice acts as a frozen snapshot of all financial activities during that time.

Step-by-Step Business Flow:

Parameter Selection:

User selects the Customer (Supplier or Retailer).

User defines the Start Date and End Date for the invoice period (e.g., the full month of Farvardin).

Data Aggregation & Snapshot:

The system queries the central ledger (CustomerTransactions) for all records belonging to this customer within the specified date range.

Crucial Logic: The system calculates the Previous Balance (the final balance from the very last invoice before this Start Date) and the Final Balance (Previous Balance + Sum of transactions in this date range).

Locking & Prevention of Duplication:

The system checks if an invoice for this exact Customer and exact date range has already been generated. If yes, it prevents a duplicate.

The system creates a permanent Invoice record and a list of InvoiceDetails (which is a copied snapshot of every transaction inside that date range).

Finalization:

Once the Invoice record is saved to the database, it acts as an immutable document.

If the User discovers an error after generating the invoice:

They must first mark the existing Invoice as "Cancelled" (Voided).

Then, they go back to the operational workflows (Workflow 3, 4, 5), fix the incorrect transaction(s), and generate a brand-new Invoice with a new Invoice Number for the same date range.