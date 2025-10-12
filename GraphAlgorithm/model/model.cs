using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FlightRouting.Model
{
    public class Route
    {
        public string Source { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public int SourceId { get; set; }
        public int DestinationId { get; set; }
        public int Stops { get; set; }
    }

    public class Graph
    {
        public Dictionary<string, List<(string, int)>> AdjacencyList { get; set; }

        public Graph()
        {
            AdjacencyList = new Dictionary<string, List<(string, int)>>();
        }

        public void AddEdge(string source, string destination, int weight)
        {
            if (!AdjacencyList.ContainsKey(source))
                AdjacencyList[source] = new List<(string, int)>();
            AdjacencyList[source].Add((destination, weight));

            // Ensure destination exists in the graph
            if (!AdjacencyList.ContainsKey(destination))
                AdjacencyList[destination] = new List<(string, int)>();
        }

        public static Graph LoadFromCsv(string path, int limit = 1000)
        {
            var graph = new Graph();
            var lines = File.ReadAllLines(path).Skip(1).Take(limit);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                string src = parts[2].Trim();
                string dest = parts[4].Trim();

                if (dest == "\\N") continue;

                int weight = 1; // simplified weight
                graph.AddEdge(src, dest, weight);
            }

            return graph;
        }
    }
}
