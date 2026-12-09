Question:
You are building an e-commerce platform that needs to support multiple payment methods (like Credit Cards and PayPal). Each payment method requires a different validation and execution process, but the main checkout pipeline should treat them uniformly.
Requirements:
1.	Create an abstract class named PaymentProcessor that contains:
o	A protected property Amount.
o	An abstract method ProcessPayment().
o	A concrete method PrintReceipt() that outputs a generic message including the payment amount.
2.	Create two derived classes: CreditCardProcessor and PayPalProcessor.
3.	Implement unique logic inside ProcessPayment() for each derived class (e.g., simulating a card authorization vs. a PayPal login check).
4.	Demonstrate dynamic polymorphism by creating a list of PaymentProcessor objects containing instances of both derived classes, and loop through them to process payments and print receipts.
