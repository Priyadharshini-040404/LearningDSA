using System;
using System.IO;
using Models;
using Controllers;
using Views;

class Program
{
    static void Main(string[] args)
    {
        string filePath = "Data/user_funnels.csv";

        // Initialize HashMap with chaining collision handling
        var hashMap = new HashMap<string, Customer>(1024, true);
        var controller = new CustomerController(hashMap);
        var view = new CustomerView();

        // Load CSV data into HashMap
        if (File.Exists(filePath))
        {
            bool firstLine = true;
            foreach (var line in File.ReadLines(filePath))
            {
                if (firstLine) { firstLine = false; continue; } // skip header
                var parts = line.Split(',');
                if (parts.Length < 8) continue;

                string mqlId = parts[0];
                string leadBehaviour = parts[7]; // example: treat as product/lead

                controller.AddOrUpdateCustomer(mqlId, leadBehaviour);
            }
            Console.WriteLine("CSV data loaded successfully.");
        }
        else
        {
            Console.WriteLine("CSV file not found at path: " + filePath);
        }

        // Interactive menu
        while (true)
        {
            Console.WriteLine("\n--- Customer HashMap Menu ---");
            Console.WriteLine("1. Insert / Add Purchase");
            Console.WriteLine("2. Remove Customer");
            Console.WriteLine("3. Search Customer");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Enter MQL ID: ");
                string id = Console.ReadLine();
                Console.Write("Enter Product / Lead: ");
                string product = Console.ReadLine();
                controller.AddOrUpdateCustomer(id, product);
                Console.WriteLine("Inserted / Updated successfully.");
            }
            else if (choice == "2")
            {
                Console.Write("Enter MQL ID to remove: ");
                string id = Console.ReadLine();
                controller.RemoveCustomer(id);
                Console.WriteLine("Customer removed successfully.");
            }
            else if (choice == "3")
            {
                Console.Write("Enter MQL ID to search: ");
                string id = Console.ReadLine();
                var customer = controller.GetCustomer(id);
                view.Display(customer);
            }
            else if (choice == "4")
            {
                Console.WriteLine("Exiting program...");
                break;
            }
            else
            {
                Console.WriteLine("Invalid choice. Try again.");
            }
        }
    }
}