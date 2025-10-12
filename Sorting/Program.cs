using System;
using EcomMVC.Controller;

namespace EcomMVC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"Data\ecom.csv"; // your CSV path
            TransactionController controller = new();

            controller.LoadData(path);

            Console.WriteLine("Top 50 transactions by Transaction Date (Bubble Sort):");
            controller.SortByDate();

            Console.WriteLine("Top 50 transactions by Purchase Amount (Quick Sort):");
            controller.SortByAmount();

            Console.WriteLine("Top 50 transactions by User Name (Merge Sort):");
            controller.SortByUserName();

            Console.WriteLine("Top 50 transactions by Country (Heap Sort):");
            controller.SortByCountry();

            Console.WriteLine("All sorting and top 50 display operations completed.");
        }
    }
}
