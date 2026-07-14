Title: Payment Processing & Historical Correction (Reversals)

Objective:
To record cash or check payments made to Suppliers (to reduce debt) or received from Retail Customers (to reduce their receivable). This workflow also defines how to correct a past mistake without breaking the financial history.

Step-by-Step Business Flow:

Recording a Payment:

User selects the Customer (Supplier or Retailer).

User enters the payment Amount, the Payment Date, and the Payment Type (Cash, Check).

Business Rule: The system records this as a Negative (-) Amount in the central ledger for both Suppliers (reducing store debt) and Retailers (reducing their receivable).

Correcting a Past Mistake (The Reversal Flow):

Scenario: User realizes they recorded a $2,000 payment to a Supplier on July 4th, but it should have been $3,000.

Step 1 (Neutralization): The User opens the incorrect payment record and clicks "Reverse".

Step 2 (System Action): The system does NOT delete the old record. Instead, it creates a new transaction with the exact opposite value (e.g., +$2,000) and explicitly links it to the original incorrect transaction as a "Reversal". The original transaction is marked as "Reversed" internally.

Step 3 (New Correct Entry): The User records a brand new, correct payment for $3,000.

Result: The ledger's SUM calculation automatically ignores the reversed transaction, and the final balance is mathematically perfect without altering history.