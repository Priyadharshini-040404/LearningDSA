using DivideAndConquer.Controllers;
using DivideAndConquer.Views;
using System;

namespace DivideAndConquer

{

    class Program

    {

        static void Main(string[] args)

        {

            string path = @"C:\Users\priyadharshini.arula\Desktop\LearnDSA\DivideandConquer\Data\olist_dataset.csv";

            var controller = new OrderController();

            var view = new OrderView();

            int loadLimit = 1000;

            while (true)

            {

                Console.WriteLine("\n--- MENU ---");

                Console.WriteLine("1. Merge Sort");

                Console.WriteLine("2. Quick Sort");

                Console.WriteLine("3. Binary Search");

                Console.WriteLine("4. Exit");

                Console.Write("Enter option: ");

                string? input = Console.ReadLine()?.Trim();

                if (input == "4")

                {

                    Console.WriteLine("Exiting program.");

                    break;

                }

                controller.LoadData(path, loadLimit);

                if (controller.Orders.Count == 0)

                {

                    Console.WriteLine("No data loaded. Check CSV path or file format.");

                    continue;

                }

                switch (input)

                {

                    case "1":

                        controller.PerformMergeSort();

                        controller.DisplaySample();

                        break;

                    case "2":

                        controller.PerformQuickSort();

                        controller.DisplaySample();

                        break;

                    case "3":

                        controller.PerformQuickSort(); // sort first before binary search

                        Console.Write("Enter price to search: ");

                        if (double.TryParse(Console.ReadLine(), out double price))

                        {

                            int index = controller.PerformBinarySearch(price, 0.01);

                            if (index >= 0)

                            {

                                var found = controller.Orders[index];

                                Console.WriteLine($"Price {price} found at index {index}.");

                                Console.WriteLine($"Order ID: {found.OrderId}, Product ID: {found.ProductId}, Price: {found.Price}");

                            }

                            else

                            {

                                Console.WriteLine($"Price {price} not found.");

                            }

                        }

                        else

                        {

                            Console.WriteLine("Invalid input.");

                        }

                        break;

                    default:

                        Console.WriteLine("Invalid option.");

                        break;

                }

            }

        }

    }

}
 