using System;
using System.Collections.Generic;
using System.Linq;

namespace FlightRouting.Model
{
    public class Algorithms
    {
        // Dijkstra's Algorithm
        public static (Dictionary<string, int>, Dictionary<string, string>) Dijkstra(Graph graph, string start)
        {
            var distances = graph.AdjacencyList.ToDictionary(k => k.Key, v => int.MaxValue);
            var previous = new Dictionary<string, string>();
            var queue = new List<string>(graph.AdjacencyList.Keys);

            distances[start] = 0;

            while (queue.Any())
            {
                var current = queue.OrderBy(n => distances[n]).First();
                queue.Remove(current);

                foreach (var (neighbor, weight) in graph.AdjacencyList[current])
                {
                    int alt = distances[current] + weight;
                    if (alt < distances[neighbor])
                    {
                        distances[neighbor] = alt;
                        previous[neighbor] = current;
                    }
                }
            }

            return (distances, previous);
        }

        // A* Algorithm (simplified, heuristic=0 for now)
        public static (List<string>, int) AStar(Graph graph, string start, string goal)
        {
            var openSet = new HashSet<string> { start };
            var cameFrom = new Dictionary<string, string>();

            var gScore = graph.AdjacencyList.ToDictionary(n => n.Key, n => int.MaxValue);
            gScore[start] = 0;

            var fScore = graph.AdjacencyList.ToDictionary(n => n.Key, n => int.MaxValue);
            fScore[start] = Heuristic(start, goal);

            while (openSet.Count > 0)
            {
                var current = openSet.OrderBy(n => fScore[n]).First();
                if (current == goal)
                    return (ReconstructPath(cameFrom, current), gScore[goal]);

                openSet.Remove(current);

                foreach (var (neighbor, weight) in graph.AdjacencyList[current])
                {
                    int tentativeG = gScore[current] + weight;
                    if (tentativeG < gScore[neighbor])
                    {
                        cameFrom[neighbor] = current;
                        gScore[neighbor] = tentativeG;
                        fScore[neighbor] = gScore[neighbor] + Heuristic(neighbor, goal);
                        openSet.Add(neighbor);
                    }
                }
            }

            return (new List<string>(), int.MaxValue); // Path not found
        }

        private static List<string> ReconstructPath(Dictionary<string, string> cameFrom, string current)
        {
            var totalPath = new List<string> { current };
            while (cameFrom.ContainsKey(current))
            {
                current = cameFrom[current];
                totalPath.Insert(0, current);
            }
            return totalPath;
        }

        private static int Heuristic(string a, string b)
        {
            // Simplified heuristic for A*, could be distance if available
            return 0;
        }
    }
}
