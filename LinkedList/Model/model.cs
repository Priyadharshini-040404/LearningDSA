using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace LinkedListMVC.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int Year { get; set; }
        public double Rating { get; set; }
    }
    public static class MovieLoader
    {
        private static string[] SplitCsvLine(string line)
        {
            var values = new List<string>();
            bool insideQuotes = false;
            var cur = string.Empty;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    insideQuotes = !insideQuotes;
                    continue;
                }

                if (c == ',' && !insideQuotes)
                {
                    values.Add(cur);
                    cur = string.Empty;
                }
                else cur += c;
            }
            values.Add(cur);
            return values.ToArray();
        }

        public static List<Movie> LoadCsv(string filePath)
        {
            var list = new List<Movie>();
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                return list;
            }

            var lines = File.ReadAllLines(filePath)
                            .Where(l => !string.IsNullOrWhiteSpace(l))
                            .ToArray();
            if (lines.Length == 0) return list;

            // parse header and detect indices
            var headerTokens = SplitCsvLine(lines[0]);
            int idxId = -1, idxTitle = -1, idxGenre = -1, idxYear = -1, idxRating = -1;

            for (int i = 0; i < headerTokens.Length; i++)
            {
                var h = headerTokens[i].Trim().ToLower();
                if (idxId == -1 && (h.Contains("id") || h.Contains("tconst") || h.Contains("imdb_title_id") || h.Contains("const")))
                    idxId = i;
                if (idxTitle == -1 && (h.Contains("title") || h.Contains("primarytitle") || h.Contains("originaltitle") || h.Contains("name")))
                    idxTitle = i;
                if (idxGenre == -1 && (h.Contains("genre") || h.Contains("genres")))
                    idxGenre = i;
                if (idxYear == -1 && (h.Contains("year") || h.Contains("start") || h.Contains("release")))
                    idxYear = i;
                if (idxRating == -1 && (h.Contains("rating") || h.Contains("averagerating") || h.Contains("avg") || h.Contains("score")))
                    idxRating = i;
            }

            int idCounter = 1; // Always start incrementing ID

            // process data lines (skip header)
            foreach (var raw in lines.Skip(1))
            {
                var tokens = SplitCsvLine(raw);
                if (tokens.Length == 0) continue;

                string safe(int idx) => (idx >= 0 && idx < tokens.Length) ? tokens[idx].Trim() : string.Empty;

                string title = string.Empty;
                string genre = string.Empty;
                int year = 0;
                double rating = 0.0;

                // Use header mapping where possible
                if (idxTitle >= 0) title = safe(idxTitle);
                if (idxGenre >= 0) genre = safe(idxGenre);
                if (idxYear >= 0) int.TryParse(safe(idxYear), out year);
                if (idxRating >= 0) double.TryParse(safe(idxRating), out rating);

                // Heuristics if title missing
                if (string.IsNullOrWhiteSpace(title))
                {
                    title = tokens.OrderByDescending(t => t.Length)
                                  .FirstOrDefault(t => t.Any(char.IsLetter))?.Trim() ?? "(unknown title)";
                }

                // Heuristics for year
                if (year == 0)
                {
                    foreach (var t in tokens)
                    {
                        if (int.TryParse(t, out int y) && y >= 1800 && y <= 2100)
                        {
                            year = y;
                            break;
                        }
                    }
                }

                // Heuristics for rating
                if (rating == 0.0)
                {
                    foreach (var t in tokens)
                    {
                        if (double.TryParse(t, out double r) && r >= 0 && r <= 10)
                        {
                            rating = r;
                            break;
                        }
                    }
                }

                // Heuristics for genre
                if (string.IsNullOrWhiteSpace(genre) && tokens.Length >= 3)
                {
                    var possible = tokens.FirstOrDefault(t => t != title && t.Length <= 30 && t.Any(char.IsLetter));
                    if (possible != null) genre = possible;
                }

                genre = string.IsNullOrWhiteSpace(genre) ? "(unknown)" : genre;

                // Assign incrementing ID here
                list.Add(new Movie
                {
                    Id = idCounter++,
                    Title = title,
                    Genre = genre,
                    Year = year,
                    Rating = rating
                });
            }

            Console.WriteLine($"✅ Loaded {list.Count} movies from CSV with incrementing IDs.");
            return list;
        }


        public static List<Movie> TopRated(List<Movie> movies, int startYear, int endYear, int top = 5)
        {
            return movies
                .Where(m => m.Year >= startYear && m.Year <= endYear)
                .OrderByDescending(m => m.Rating)
                .ThenBy(m => m.Title)
                .Take(top)
                .ToList();
        }
    }

    // ---------- SINGLY ----------
    public class SinglyNode
    {
        public Movie Data { get; set; }
        public SinglyNode? Next { get; set; }
        public SinglyNode(Movie m) => Data = m;
    }

    public class SinglyLinkedList
    {
        public SinglyNode? Head { get; private set; }

        public void Insert(Movie m)
        {
            var node = new SinglyNode(m);
            if (Head == null) { Head = node; return; }
            var cur = Head;
            while (cur.Next != null) cur = cur.Next;
            cur.Next = node;
        }

        public bool Update(int id, Movie updated)
        {
            var cur = Head;
            while (cur != null)
            {
                if (cur.Data.Id == id)
                {
                    cur.Data = updated;
                    return true;
                }
                cur = cur.Next;
            }
            return false;
        }

        public bool Delete(int id)
        {
            if (Head == null) return false;
            if (Head.Data.Id == id) { Head = Head.Next; return true; }
            var cur = Head;
            while (cur.Next != null && cur.Next.Data.Id != id) cur = cur.Next;
            if (cur.Next == null) return false;
            cur.Next = cur.Next.Next;
            return true;
        }

        public List<Movie> Traverse()
        {
            var res = new List<Movie>();
            var cur = Head;
            while (cur != null) { res.Add(cur.Data); cur = cur.Next; }
            return res;
        }

        public void ReverseInPlace()
        {
            SinglyNode? prev = null;
            var cur = Head;
            while (cur != null)
            {
                var nxt = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = nxt;
            }
            Head = prev;
        }
    }

    // ---------- DOUBLY ----------
    public class DoublyNode
    {
        public Movie Data { get; set; }
        public DoublyNode? Next { get; set; }
        public DoublyNode? Prev { get; set; }
        public DoublyNode(Movie m) => Data = m;
    }

    public class DoublyLinkedList
    {
        public DoublyNode? Head { get; private set; }

        public void Insert(Movie m)
        {
            var node = new DoublyNode(m);
            if (Head == null) { Head = node; return; }
            var cur = Head;
            while (cur.Next != null) cur = cur.Next;
            cur.Next = node;
            node.Prev = cur;
        }

        public bool Update(int id, Movie updated)
        {
            var cur = Head;
            while (cur != null)
            {
                if (cur.Data.Id == id) { cur.Data = updated; return true; }
                cur = cur.Next;p
            }
            return false;
        }

        public bool Delete(int id)
        {
            var cur = Head;
            while (cur != null)
            {
                if (cur.Data.Id == id)
                {
                    if (cur.Prev != null) cur.Prev.Next = cur.Next;
                    else Head = cur.Next;

                    if (cur.Next != null) cur.Next.Prev = cur.Prev;
                    return true;
                }
                cur = cur.Next;
            }
            return false;
        }

        public List<Movie> TraverseForward()
        {
            var res = new List<Movie>();
            var cur = Head;
            while (cur != null) { res.Add(cur.Data); cur = cur.Next; }
            return res;
        }

        public List<Movie> TraverseBackward()
        {
            var res = new List<Movie>();
            var cur = Head;
            if (cur == null) return res;
            while (cur.Next != null) cur = cur.Next;
            while (cur != null) { res.Add(cur.Data); cur = cur.Prev; }
            return res;
        }

        public void ReverseInPlace()
        {
            var cur = Head;
            DoublyNode? newHead = null;
            while (cur != null)
            {
                var next = cur.Next;
                // swap next and prev
                var tmp = cur.Next;
                cur.Next = cur.Prev;
                cur.Prev = tmp;
                newHead = cur;
                cur = next;
            }
            Head = newHead;
        }
    }

    // ---------- CIRCULAR ----------
    public class CircularNode
    {
        public Movie Data { get; set; }
        public CircularNode? Next { get; set; }
        public CircularNode(Movie m) => Data = m;
    }

    public class CircularLinkedList
    {
        public CircularNode? Head { get; private set; }

        public void Insert(Movie m)
        {
            var node = new CircularNode(m);
            if (Head == null)
            {
                Head = node;
                node.Next = Head;
                return;
            }

            var cur = Head;
            while (cur.Next != Head) cur = cur.Next!;
            cur.Next = node;
            node.Next = Head;
        }

        public bool Update(int id, Movie updated)
        {
            if (Head == null) return false;
            var cur = Head;
            do
            {
                if (cur.Data.Id == id) { cur.Data = updated; return true; }
                cur = cur.Next!;
            } while (cur != Head);
            return false;
        }

        public bool Delete(int id)
        {
            if (Head == null) return false;
            CircularNode? cur = Head;
            CircularNode? prev = null;
            do
            {
                if (cur.Data.Id == id)
                {
                    if (prev != null)
                    {
                        prev.Next = cur.Next;
                        if (cur == Head) Head = cur.Next;
                    }
                    else
                    {
                        // deleting head
                        if (Head.Next == Head) Head = null;
                        else
                        {
                            // find last
                            var last = Head;
                            while (last.Next != Head) last = last.Next!;
                            Head = Head.Next;
                            last.Next = Head;
                        }
                    }
                    return true;
                }
                prev = cur;
                cur = cur.Next!;
            } while (cur != Head);
            return false;
        }

        public List<Movie> Traverse()
        {
            var res = new List<Movie>();
            if (Head == null) return res;
            var cur = Head;
            do { res.Add(cur.Data); cur = cur.Next!; } while (cur != Head);
            return res;
        }

        public void ReverseInPlace()
        {
            if (Head == null || Head.Next == Head) return;
            CircularNode? prev = null;
            var cur = Head;
            do
            {
                var nxt = cur.Next;
                cur.Next = prev;
                prev = cur;
                cur = nxt!;
            } while (cur != Head);
            // fix head pointer and last->next
            Head.Next = prev;
            Head = prev;
        }
    }
}
