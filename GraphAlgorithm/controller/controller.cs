    using System;
    using FlightRouting.Model;
    using FlightRouting.View;
    using System.Collections.Generic;

    namespace FlightRouting.Controller
    {
        public class RouteController
        {
            private Graph graph;
            private RouteView view;

            public RouteController(string csvPath)
            {
                graph = Graph.LoadFromCsv(csvPath, 1000);
                view = new RouteView();
            }

            public void RunDijkstra(string start)
            {
                var (distances, _) = Algorithms.Dijkstra(graph, start);
                view.DisplayDijkstraResult(distances, start);
            }

            public void RunAStar(string start, string goal)
            {
                var (path, cost) = Algorithms.AStar(graph, start, goal);
                view.DisplayAStarResult(path, cost);
            }
        }
    }
