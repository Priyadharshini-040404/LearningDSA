using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TitanicMVC.Models
{
    public class Passenger
    {
        public int PassengerId { get; set; }
        public string Name { get; set; }
        public string Sex { get; set; }
        public int Pclass { get; set; }
        public double Age { get; set; }
        public double Fare { get; set; }
        public int Survived { get; set; }
    }

    public class PassengerModel
    {
        public List<Passenger> Passengers { get; private set; } = new List<Passenger>();

        public void LoadData(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("❌ File not found: " + filePath);
                return;
            }

            var lines = File.ReadAllLines(filePath).Skip(1); // Skip header

            foreach (var line in lines)
            {
                var cols = SplitCsvLine(line);
                try
                {
                    Passengers.Add(new Passenger
                    {
                        PassengerId = int.Parse(cols[0]),
                        Survived = string.IsNullOrWhiteSpace(cols[1]) ? 0 : int.Parse(cols[1]),
                        Pclass = string.IsNullOrWhiteSpace(cols[2]) ? 0 : int.Parse(cols[2]),
                        Name = cols[3],
                        Sex = cols[4],
                        Age = string.IsNullOrWhiteSpace(cols[5]) ? 0 : double.Parse(cols[5]),
                        Fare = string.IsNullOrWhiteSpace(cols[9]) ? 0 : double.Parse(cols[9])
                    });
                }
                catch { continue; }
            }
        }

        private string[] SplitCsvLine(string line)
        {
            var values = new List<string>();
            bool insideQuotes = false;
            string value = "";

            foreach (char c in line)
            {
                if (c == '"') insideQuotes = !insideQuotes;
                else if (c == ',' && !insideQuotes)
                {
                    values.Add(value);
                    value = "";
                }
                else value += c;
            }
            values.Add(value);
            return values.ToArray();
        }

        // --- Array Operations (Top 5) ---
        public double[] Top5Ages1D()
        {
            return Passengers.Take(5).Select(p => p.Age).ToArray();
        }

        public string[,] Top5_2DArray()
        {
            var top5 = Passengers.Take(5).ToList();
            string[,] arr = new string[5, 3];
            for (int i = 0; i < 5; i++)
            {
                arr[i, 0] = top5[i].Name;
                arr[i, 1] = top5[i].Sex;
                arr[i, 2] = top5[i].Pclass.ToString();
            }
            return arr;
        }

        public string[][] Top5JaggedArray()
        {
            return Passengers.Take(5)
                .Select(p => new string[] { p.Name, p.Sex, p.Fare.ToString("F2") })
                .ToArray();
        }

        public Passenger[,] Top5RectangularArray()
        {
            var top5 = Passengers.Take(5).ToList();
            Passenger[,] arr = new Passenger[5, 1];
            for (int i = 0; i < 5; i++) arr[i, 0] = top5[i];
            return arr;
        }

        // --- Searching ---
        public Passenger LinearSearchByName(string name)
        {
            return Passengers.FirstOrDefault(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }

        public Passenger BinarySearchById(int id)
        {
            var sorted = Passengers.OrderBy(p => p.PassengerId).ToList();
            int left = 0, right = sorted.Count - 1;
            while (left <= right)
            {
                int mid = (left + right) / 2;
                if (sorted[mid].PassengerId == id) return sorted[mid];
                else if (id < sorted[mid].PassengerId) right = mid - 1;
                else left = mid + 1;
            }
            return null;
        }

        // --- Sorting (Top 10) ---
        public List<Passenger> Top10SortedByAge() => Passengers.OrderBy(p => p.Age).Take(10).ToList();
        public List<Passenger> Top10SortedByFare() => Passengers.OrderBy(p => p.Fare).Take(10).ToList();
        public List<Passenger> Top10SortedBySurvival() => Passengers.OrderByDescending(p => p.Survived).Take(10).ToList();

        // --- Frequency Analysis ---
        public IEnumerable<(int Pclass, string Sex, int Total, int Survived, double Rate)> FrequencyAnalysis()
        {
            return Passengers
                .GroupBy(p => new { p.Pclass, p.Sex })
                .Select(g => (
                    g.Key.Pclass,
                    g.Key.Sex,
                    Total: g.Count(),
                    Survived: g.Count(p => p.Survived == 1),
                    Rate: (double)g.Count(p => p.Survived == 1) / g.Count() * 100
                ));
        }
    }
}
