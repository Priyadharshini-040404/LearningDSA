// View.cs
using System;
using System.Collections.Generic;
using LinkedListMVC.Models;

namespace LinkedListMVC.Views
{
    public class MovieView
    {
        public void ShowList(string title, List<Movie> movies)
        {
            Console.WriteLine($"\n--- {title} ---");
            if (movies.Count == 0) { Console.WriteLine("(empty)"); return; }
            Console.WriteLine($"{"Id",4} | {"Title",-40} | {"Genre",-12} | {"Year",4} | {"Rating",6}");
            Console.WriteLine(new string('-', 78));
            foreach (var m in movies)
            {
                Console.WriteLine($"{m.Id,4} | {Truncate(m.Title, 40),-40} | {Truncate(m.Genre, 12),-12} | {m.Year,4} | {m.Rating,6:F1}");
            }
        }

        public void ShowMessage(string msg)
        {
            Console.WriteLine(msg);
        }

        private string Truncate(string s, int max) => (s.Length <= max) ? s : s.Substring(0, max - 3) + "...";
    }
}
