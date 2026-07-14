Title: Recording Purchases from Farmers (Suppliers)

Objective:
To record the delivery of raw materials (e.g., raw milk, yogurt base) from a Supplier/Farmer (Customer) to the Store. This workflow generates a financial debt owed by the Store to the Supplier and increases the physical warehouse stock.

Step-by-Step Business Flow:

Customer Selection:

The User (Store Manager or Employee) selects the Supplier (Customer) from the list of active customers.

Business Rule: The system must ensure this customer is registered and active.

Product Selection:

The User selects the Product being delivered (e.g., Raw Milk).

The system validates that the selected product is active and belongs to the current Store.

Automatic Price Determination (The Pricing Engine):

When the Product is selected, the system must determine the correct Unit Price for this specific purchase. The logic is executed in the following strict order of priority:

Priority 1 (Contract Price): The system checks if there is an active record in the Customer Product Price table for this specific Customer and Product, effective on the current date (or Entry Date). If found, this price is used.

Priority 2 (General Buy Price): If no specific contract price exists, the system looks at the Product Prices table for the current date to find the BuyPrice. If found, this price is used.

Fallback: If no price is found in either table, the system raises an error (or prompts the User to manually enter a price) to prevent zero-value entries.

The system automatically fills the Unit Price field in the form based on this logic, but allows the User to manually override it if necessary.

Quantity & Total Calculation:

The User enters the physical quantity delivered (e.g., 120 kg or 50 liters).

The system automatically calculates the Total Amount using the formula: Total Amount = Quantity × Unit Price.

Operational & Financial Recording:

Upon submission, the system performs two simultaneous actions:

Physical Inventory: The system records the operational entry (Purchase Entry) and increases the warehouse stock level for that product by the entered Quantity.

Financial Ledger: The system automatically creates a financial transaction in the central ledger.

Crucial Financial Rule: This transaction is recorded as a Positive (+) Amount. This explicitly indicates that the Store is now indebted to the Supplier for this amount.

Completion:

The purchase is finalized. The Supplier's balance is updated, and the product is now available for sale or further processing.