using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TitanicSearchMVC.Model
{
    // 🧠 Passenger data model
    public class Passenger
    {
        public string? PassengerId { get; set; }
        public string? Survived { get; set; }
        public string? Pclass { get; set; }
        public string? Name { get; set; }
        public string? Sex { get; set; }
        public double Age { get; set; }
    }

    // 🧩 PassengerModel (handles data loading + search logic)
    public class PassengerModel
    {
        public List<Passenger> Passengers { get; set; } = new List<Passenger>();

        // 📂 Load data from CSV
        public void LoadData(string filePath)
        {
            Passengers.Clear();

            if (!File.Exists(filePath))
            {
                Console.WriteLine("❌ File not found: " + filePath);
                return;
            }

            var lines = File.ReadAllLines(filePath).Skip(1);

            foreach (var line in lines)
            {
                var values = line.Split(',');

                if (values.Length < 6)
                    continue;

                if (!double.TryParse(values[5], out double age))
                    continue;

                if (age > 0)
                {
                    Passengers.Add(new Passenger
                    {
                        PassengerId = values[0],
                        Survived = values[1],
                        Pclass = values[2],
                        Name = values[3],
                        Sex = values[4],
                        Age = age
                    });
                }
            }

            Passengers = Passengers.OrderBy(p => p.Age).ToList();

            Console.WriteLine("\n✅ Data loaded successfully. Sample ages:");
            foreach (var p in Passengers.Take(10))
                Console.WriteLine($"Age: {p.Age}");
        }

        // 🔎 Linear Search
        public Passenger? LinearSearch(double age)
        {
            foreach (var p in Passengers)
            {
                if (Math.Abs(p.Age - age) <= 0.5)
                    return p;
            }
            return null;
        }

        // ⚙️ Binary Search
        public Passenger? BinarySearch(double age)
        {
            int left = 0;
            int right = Passengers.Count - 1;

            while (left <= right)
            {
                int mid = (left + right) / 2;
                double midAge = Passengers[mid].Age;

                if (Math.Abs(midAge - age) <= 0.5)
                    return Passengers[mid];
                else if (midAge < age)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return null;
        }

        // ⚡ Jump Search
        public Passenger? JumpSearch(double age)
        {
            int n = Passengers.Count;
            int step = (int)Math.Floor(Math.Sqrt(n));
            int prev = 0;

            while (prev < n && Passengers[Math.Min(step, n) - 1].Age < age)
            {
                prev = step;
                step += (int)Math.Floor(Math.Sqrt(n));
                if (prev >= n)
                    return null;
            }

            for (int i = prev; i < Math.Min(step, n); i++)
            {
                if (Math.Abs(Passengers[i].Age - age) <= 0.5)
                    return Passengers[i];
            }

            return null;
        }
    }
}
