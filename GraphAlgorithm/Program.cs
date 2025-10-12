using System;
using FlightRouting.Controller;

namespace FlightRouting
{
    class Program
    {
        static void Main(string[] args)
        {
            string csvPath = @"Data/routes.csv";
            var controller = new RouteController(csvPath);

            Console.WriteLine("Dijkstra Example from DME:");
            controller.RunDijkstra("DME");

            Console.WriteLine("\nA* Search Example from DME to KZN:");
            controller.RunAStar("DME", "KZN");

            Console.ReadLine();
        }
    }
}
