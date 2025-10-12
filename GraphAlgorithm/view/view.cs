using System;
using System.Collections.Generic;

namespace FlightRouting.View
{
    public class RouteView
    {
        public void DisplayDijkstraResult(Dictionary<string, int> distances, string start)
        {
            Console.WriteLine($"Shortest distances from {start}:");
            foreach (var kv in distances)
                Console.WriteLine($"{kv.Key} : {kv.Value}");
        }

        public void DisplayAStarResult(List<string> path, int cost)
        {
            Console.WriteLine("A* Shortest Path:");
            Console.WriteLine(string.Join(" -> ", path));
            Console.WriteLine($"Total cost: {cost}");
        }
    }
}
