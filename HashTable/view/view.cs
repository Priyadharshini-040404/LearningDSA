using System;
using Models;

namespace Views
{
    public class CustomerView
    {
        public void Display(Customer customer)
        {
            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            Console.WriteLine($"MQL ID: {customer.MqlId}");
            Console.WriteLine("Products / Leads:");
            foreach (var p in customer.Products)
                Console.WriteLine($"- {p}");
        }
    }
}