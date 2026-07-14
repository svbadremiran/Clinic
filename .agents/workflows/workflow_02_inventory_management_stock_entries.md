Title: Inventory Management & Stock Adjustments

Objective:
To manage the physical stock of products (Milk, Yogurt, Cheese) in the store's warehouse. This workflow handles incoming stock, outgoing stock, and operational losses, independent of financial debt.

Step-by-Step Business Flow:

Initial Stock Setup:

When the Store is first created, when the Owner of that store logs in, we should show a wizard to create products and enter a starting quantity for each product in a different layout with nice ui ux design.

This is recorded purely as an inventory addition without any financial debt associated with it.

Operational Stock Adjustments (Waste/Loss):

When products spoil (milk turns sour), break, or expire, the user records a "Waste Entry."

Business Rule: The quantity is entered as a negative number to reduce the warehouse stock.

The system records the specific reason for the loss (e.g., Expired, Broken, Spilled).

Stock Reconciliation:

If the physical stock counted in the warehouse does not match the software's calculated stock, the User can perform a manual "Inventory Correction."

The system allows positive (add missing stock) or negative (remove excess stock) adjustments to match reality.

Availability:

These inventory records do not generate any ledger balances for customers. They strictly affect the real-time stock level calculation for future Sales and Purchases.