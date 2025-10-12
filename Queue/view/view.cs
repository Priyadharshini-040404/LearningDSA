using System;
using System.Collections.Generic;
using QueueApp.Model;

namespace QueueApp.View
{
    public class QueueView
    {
        public void DisplaySimpleQueue(IEnumerable<Tweet> tweets)
        {
            Console.WriteLine("=== Simple Queue ===");
            int idx = 1;
            foreach (var t in tweets)
            {
                Console.WriteLine($"{idx}. {t}");
                idx++;
            }
            if (idx == 1) Console.WriteLine("[Empty]");
            Console.WriteLine();
        }

        public void DisplayCircularQueue(IEnumerable<Tweet> tweets)
        {
            Console.WriteLine("=== Circular Queue ===");
            int idx = 1;
            foreach (var t in tweets)
            {
                Console.WriteLine($"{idx}. {t}");
                idx++;
            }
            if (idx == 1) Console.WriteLine("[Empty]");
            Console.WriteLine();
        }

        public void DisplayPriorityQueue(IEnumerable<(int priority, Tweet data)> tweets)
        {
            Console.WriteLine("=== Priority Queue (Urgent First) ===");
            int idx = 1;
            foreach (var t in tweets)
            {
                Console.WriteLine($"{idx}. {t.data.Text} (Priority: {t.priority})");
                idx++;
            }
            if (idx == 1) Console.WriteLine("[Empty]");
            Console.WriteLine();
        }

        public void DisplayDeque(IEnumerable<Tweet> tweets)
        {
            Console.WriteLine("=== Deque (Double-ended Queue) ===");
            int idx = 1;
            foreach (var t in tweets)
            {
                Console.WriteLine($"{idx}. {t}");
                idx++;
            }
            if (idx == 1) Console.WriteLine("[Empty]");
            Console.WriteLine();
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
