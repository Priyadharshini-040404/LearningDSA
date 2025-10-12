using System;

using System.Collections.Generic;

using System.IO;

using System.Linq;

using DivideAndConquer.Models;

namespace DivideAndConquer.Controllers

{

    public class OrderController

    {

        public List<OrderItem> Orders { get; private set; } = new List<OrderItem>();

        public void LoadData(string path, int rowLimit = 1000)

        {

            Orders.Clear();

            if (!File.Exists(path))

            {

                Console.WriteLine("CSV file not found: " + path);

                return;

            }

            try

            {

                using var sr = new StreamReader(path);

                string headerLine = sr.ReadLine(); // skip header

                int count = 0;

                while (!sr.EndOfStream && count < rowLimit)

                {

                    string line = sr.ReadLine();

                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // split safely - some CSVs contain commas inside quotes; use simple split if dataset is clean

                    var values = line.Split(',');

                    // Try to detect price column position — assume last column is price if there are >4 columns

                    if (values.Length < 4) continue;

                    bool parsedPrice = double.TryParse(values[values.Length - 1], out double price);

                    // If parsing failed and the file has known layout, try index 3 as fallback

                    if (!parsedPrice && values.Length >= 4)

                        parsedPrice = double.TryParse(values[3], out price);

                    Orders.Add(new OrderItem

                    {

                        OrderId = values[0],

                        ProductId = values.Length > 1 ? values[1] : "",

                        SellerId = values.Length > 2 ? values[2] : "",

                        Price = parsedPrice ? price : 0.0

                    });

                    count++;

                }

                Console.WriteLine($"Loaded {Orders.Count} rows (limit = {rowLimit}).");

            }

            catch (Exception ex)

            {

                Console.WriteLine("Error loading CSV: " + ex.Message);

            }

        }

        public void PerformMergeSort()

        {

            Orders = MergeSort.Sort(Orders);

        }

        public void PerformQuickSort()

        {

            QuickSort.Sort(Orders, 0, Math.Max(0, Orders.Count - 1));

        }

        public int PerformBinarySearch(double targetPrice, double tolerance = 0.01)

        {

            // create sorted copy for safe binary search (does not mutate original)

            var sorted = MergeSort.Sort(new List<OrderItem>(Orders));

            return BinarySearch.Search(sorted, targetPrice, tolerance);

        }

        public void DisplaySample(int count = 10)

        {

            Console.WriteLine("\nSample rows:");

            for (int i = 0; i < Math.Min(count, Orders.Count); i++)

            {

                Console.WriteLine($"{i}: OrderId={Orders[i].OrderId}, Price={Orders[i].Price}");

            }

        }

    }

}
 