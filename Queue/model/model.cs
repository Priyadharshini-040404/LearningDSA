using System;
using System.Collections.Generic;
using System.IO;
namespace QueueApp.Model
{
    // ---------------- STOCK-LIKE DATA: Customer Tweet ----------------
    public class Tweet
    {
        public string Text { get; set; }
        public int Priority { get; set; } // lower = urgent
        public override string ToString() => $"{Text} (Priority: {Priority})";
    }
    // ---------------- SIMPLE QUEUE ----------------
    public class SimpleQueue<T>
    {
        private Queue<T> queue = new Queue<T>();
        public void Enqueue(T item) => queue.Enqueue(item);
        public T Dequeue() => queue.Count > 0 ? queue.Dequeue() : default;
        public IEnumerable<T> GetAll() => queue;
    }
    // ---------------- CIRCULAR QUEUE ----------------
    public class CircularQueue<T>
    {
        private T[] items;
        private int front, rear, size, capacity;
        public CircularQueue(int capacity)
        {
            this.capacity = capacity;
            items = new T[capacity];
            front = size = 0;
            rear = capacity - 1;
        }
        public void Enqueue(T item)
        {
            if (size == capacity) return;
            rear = (rear + 1) % capacity;
            items[rear] = item;
            size++;
        }
        public T Dequeue()
        {
            if (size == 0) return default;
            T item = items[front];
            front = (front + 1) % capacity;
            size--;
            return item;
        }
        public IEnumerable<T> GetAll()
        {
            for (int i = 0; i < size; i++)
                yield return items[(front + i) % capacity];
        }
    }
    // ---------------- PRIORITY QUEUE ----------------
    public class PriorityQueue<T>
    {
        private List<(int priority, T data)> items = new List<(int, T)>();
        public void Enqueue(T data, int priority)
        {
            items.Add((priority, data));
            items.Sort((a, b) => a.priority.CompareTo(b.priority)); // lower = urgent
        }
        public T Dequeue()
        {
            if (items.Count == 0) return default;
            var item = items[0];
            items.RemoveAt(0);
            return item.data;
        }
        public IEnumerable<(int priority, T data)> GetAll() => items;
    }
    // ---------------- DEQUE ----------------
    public class Deque<T>
    {
        private LinkedList<T> deque = new LinkedList<T>();
        public void AddFront(T item) => deque.AddFirst(item);
        public void AddRear(T item) => deque.AddLast(item);
        public T RemoveFront()
        {
            if (deque.Count == 0) return default;
            var item = deque.First.Value;
            deque.RemoveFirst();
            return item;
        }
        public T RemoveRear()
        {
            if (deque.Count == 0) return default;
            var item = deque.Last.Value;
            deque.RemoveLast();
            return item;
        }
        public IEnumerable<T> GetAll() => deque;
    }
    // ---------------- DATA LOADER ----------------
    public class DataLoader
    {
        public static List<Tweet> LoadTweets(string filePath, int limit = 10)
        {
            var tweets = new List<Tweet>();
            foreach (var line in File.ReadLines(filePath))
            {
                var parts = line.Split(',');
                if (parts.Length > 3)
                {
                    string text = parts[3];
                    int priority = text.ToLower().Contains("urgent") || text.ToLower().Contains("outage") ? 1 : 3;
                    tweets.Add(new Tweet { Text = text, Priority = priority });
                    if (tweets.Count >= limit) break;
                }
            }
            return tweets;
        }
    }
}