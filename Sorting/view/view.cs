using System;
using System.Collections.Generic;
using EcomMVC.Model;

namespace EcomMVC.View
{
    public class TransactionView
    {
        public void DisplayTransactions(List<Transaction> transactions, int top = 50)
        {
            Console.WriteLine("Transaction_ID\tUser_Name\tAge\tCountry\tProduct_Category\tPurchase_Amount\tPayment_Method\tDate");

            int count = Math.Min(top, transactions.Count);
            for (int i = 0; i < count; i++)
            {
                var t = transactions[i];
                Console.WriteLine($"{t.TransactionID}\t{t.UserName}\t{t.Age}\t{t.Country}\t{t.ProductCategory}\t{t.PurchaseAmount}\t{t.PaymentMethod}\t{t.TransactionDate.ToShortDateString()}");
            }
            Console.WriteLine($"Displayed {count} of {transactions.Count} records.\n");
        }

        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
