// Program.cs
using System;
using LinkedListMVC.Controllers;
using LinkedListMVC.Views;

namespace LinkedListMVC
{
    class Program
    {
        static void Main()
        {
            string csvPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "imdb.csv");

            var view = new LinkedListMVC.Views.MovieView();
            var controller = new LinkedListMVC.Controllers.MovieController();

            controller.Run(csvPath);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
