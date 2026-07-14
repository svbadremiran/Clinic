Title: Recording Sales to Retail Customers

Objective:
To record the sale of finished products (Milk, Yogurt, Cheese) to Retail Customers. This workflow handles both "Anonymous Daily Cash Sales" (sales to the general public) and "Credit Sales to Specific Customers" (sales on account). It decreases inventory and, in the case of credit sales, updates the financial ledger.

Step-by-Step Business Flow:

Sale Type Identification:

The Admin must first specify the nature of the sale. The system provides two distinct paths:

Path A (Anonymous / Daily Cash Sale): The sale is to an unregistered person or the general public. No customer account is involved.

Path B (Credit Sale to Specific Customer): The sale is made to a known registered Retail Customer who will pay at a later date.

Product & Quantity Selection:

The Admin selects the Product being sold.

The Admin enters the sold Quantity.

Automatic Price Determination (The Selling Engine):

Unlike purchasing, retail sales do not support contract pricing.

When the Product is selected, the system looks at the Product Prices table for the current date to find the SellPrice.

Business Rule: If no SellPrice is found for the current date, the system raises an error (or prompts the Admin to manually enter the price).

The system automatically fills the Unit Price field based on the SellPrice.

Total Calculation:

The system automatically calculates the Total Amount using the formula: Total Amount = Quantity × SellPrice.

Inventory Adjustment:

Upon saving, the system decreases the warehouse stock level for the sold product by the sold Quantity.

Financial Recording (Conditional based on Path):

If Path A (Anonymous Sale): The system performs no financial ledger actions. The sale is considered cash-in-hand, and no customer debt is tracked.

If Path B (Credit Sale to Specific Customer):

The system automatically creates a financial transaction in the central ledger.

Crucial Financial Rule: This transaction is recorded as a Negative (-) Amount. This explicitly indicates that this Retail Customer is now indebted to the Store for this amount.

Completion:

The sale is finalized. The physical inventory is accurate, and the Retail Customer's balance (if applicable) is updated.