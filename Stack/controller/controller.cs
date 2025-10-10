using System;
using System.Linq;
using StackApp.Model;
using StackApp.View;
using System.Collections.Generic;

namespace StackApp.Controller
{
    public class StackController
    {
        private readonly StackModel model = new();
        private readonly StackView view = new();
        private List<Stock> allStocks = new();

        public void Run(string filePath)
        {
            // Load stocks from CSV
            allStocks = model.LoadStocks(filePath, 1000);
            if (allStocks.Count == 0)
            {
                view.ShowMessage($"No stocks loaded from: {filePath}");
                return;
            }

            view.ShowMessage($"Loaded {allStocks.Count} rows.");

            // Initialize stack with first 20 stocks (or less)
            int pushCount = Math.Min(20, allStocks.Count);
            model.InitializeStack(allStocks.Take(pushCount).Reverse(), pushCount);

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Undo last stock");
                Console.WriteLine("2. Redo last undone stock");
                Console.WriteLine("3. Push new stock manually");
                Console.WriteLine("4. Min/Max price in date range");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": // Undo
                        var undone = model.Undo();
                        view.ShowUndo(undone);
                        view.DisplayStack(model.GetStackSnapshot()); // display only after undo
                        break;

                    case "2": // Redo
                        var redone = model.Redo();
                        view.ShowRedo(redone);
                        view.DisplayStack(model.GetStackSnapshot()); // display only after redo
                        break;

                    case "3": // Push
                        PushNewStock();
                        view.DisplayStack(model.GetStackSnapshot()); // display only after push
                        break;

                    case "4": // Min/Max
                        QueryMinMax(); // stack is not displayed here
                        break;

                    case "5": // Exit
                        exit = true;
                        view.ShowMessage("Exiting program...");
                        break;

                    default:
                        view.ShowMessage("Invalid choice. Please enter a number from 1 to 5.");
                        break;
                }
            }
        }

        private void PushNewStock()
        {
            Console.Write("Enter date (yyyy-MM-dd): ");
            string dateStr = Console.ReadLine()!;
            Console.Write("Enter price: ");
            string priceStr = Console.ReadLine()!;

            if (DateTime.TryParse(dateStr, out var date) && double.TryParse(priceStr, out var price))
            {
                var stock = new Stock { Date = date, Price = price };
                model.PushStock(stock);
                allStocks.Add(stock); // Also add to full stock list for min/max queries
                view.ShowMessage($"Pushed: {stock.Date:yyyy-MM-dd} -> {stock.Price:F4}");
            }
            else
            {
                view.ShowMessage("Invalid input. Please try again.");
            }
        }

        private void QueryMinMax()
        {
            Console.Write("Enter start date (yyyy-MM-dd): ");
            string startStr = Console.ReadLine()!;
            Console.Write("Enter end date (yyyy-MM-dd): ");
            string endStr = Console.ReadLine()!;

            if (DateTime.TryParse(startStr, out var start) && DateTime.TryParse(endStr, out var end))
            {
                var (min, max) = model.GetMinMax(allStocks, start, end);
                view.ShowMinMax(min, max, start, end);
            }
            else
            {
                view.ShowMessage("Invalid date input. Please try again.");
            }
        }
    }
}
