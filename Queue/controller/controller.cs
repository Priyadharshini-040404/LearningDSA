using System;
using System.Collections.Generic;
using QueueApp.Model;
using QueueApp.View;

namespace QueueApp.Controller
{
    public class QueueController
    {
        private readonly QueueView view;
        private readonly List<Tweet> tweets;

        public QueueController(string filePath)
        {
            view = new QueueView();
            tweets = DataLoader.LoadTweets(filePath, 10); // load up to 10 tweets
        }

        public void Run()
        {
            Console.WriteLine("=== CUSTOMER SUPPORT QUEUE SIMULATION ===\n");

            // --- SIMPLE QUEUE (FIFO) ---
            Console.WriteLine("--- Simple Queue Processing (FIFO) ---");
            var sq = new SimpleQueue<Tweet>();
            foreach (var t in tweets) sq.Enqueue(t);

            while (true)
            {
                var t = sq.Dequeue();
                if (t == null) break;
                Console.WriteLine($"Processed: {t}");
            }
            Console.WriteLine("Simple Queue is now empty.\n");

            // --- CIRCULAR QUEUE ---
            Console.WriteLine("--- Circular Queue Processing (FIFO with fixed size) ---");
            var cq = new CircularQueue<Tweet>(tweets.Count);
            foreach (var t in tweets) cq.Enqueue(t);

            while (true)
            {
                var t = cq.Dequeue();
                if (t == null) break;
                Console.WriteLine($"Processed: {t}");
            }
            Console.WriteLine("Circular Queue is now empty.\n");

            // --- PRIORITY QUEUE ---
            Console.WriteLine("--- Priority Queue Processing (Urgent First) ---");
            var pq = new PriorityQueue<Tweet>();
            foreach (var t in tweets) pq.Enqueue(t, t.Priority);

            while (true)
            {
                var t = pq.Dequeue();
                if (t == null) break;
                Console.WriteLine($"Processed: {t}");
            }
            Console.WriteLine("Priority Queue is now empty.\n");

            // --- DEQUE (Double-Ended Queue) ---
            Console.WriteLine("--- Deque Dynamic Processing ---");
            var dq = new Deque<Tweet>();
            // Add some items to both ends for simulation
            if (tweets.Count > 0) dq.AddRear(tweets[0]);
            if (tweets.Count > 1) dq.AddRear(tweets[1]);
            dq.AddFront(new Tweet { Text = "🚨 Urgent System Down!", Priority = 1 });

            while (true)
            {
                var t = dq.RemoveFront(); // processing from front
                if (t == null) break;
                Console.WriteLine($"Processed: {t}");
            }
            Console.WriteLine("Deque is now empty.\n");

            Console.WriteLine("=== SIMULATION COMPLETE ===");
        }
    }
}
