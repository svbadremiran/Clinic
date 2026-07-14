Title: Customer Registration & Opening Balance Initialization

Objective:
To register a new person (either a Supplier/Farmer or a Retail Customer) into the system and immediately initialize their starting financial balance if they have a pre-existing debt or credit from before the software was used.

Step-by-Step Business Flow:

Identity Creation:

The Store user fills in the customer's basic info (Full Name, Code, Phone Number, Address).

The system automatically links this customer to the currently selected Store (Tenant).

Opening Balance Capture:

During the registration form, the user enters an "Initial Balance" amount.

Business Rule: A positive number (+) means the Store owes money to this customer (Supplier/Debt). A negative number (-) means this customer owes money to the Store (Retailer/Receivable). in UI we may use a ButtonGroup to indicate whether this is a creditor or debator.

Financial Recording:

Upon saving the customer, the system creates a permanent financial record (Transaction) reflecting this opening balance.

Crucial logic: This transaction does not originate from a Purchase, Sale, or Payment. It is categorized strictly as an "Opening Balance" entry with proper description.

The description of this transaction must explicitly mention: "Initial balance recorded during customer registration." in persian

Availability:

The newly created customer is now available for Purchase Entries, Sale Entries, Payments, and Invoicing. The opening balance will be included in their very first invoice.