// Controller.cs
using System;
using System.Collections.Generic;
using System.Linq;
using LinkedListMVC.Models;
using LinkedListMVC.Views;

namespace LinkedListMVC.Controllers
{
    public class MovieController
    {
        private readonly MovieView _view = new MovieView();
        private readonly SinglyLinkedList _singly = new SinglyLinkedList();
        private readonly DoublyLinkedList _doubly = new DoublyLinkedList();
        private readonly CircularLinkedList _circular = new CircularLinkedList();
        private List<Movie> _allMovies = new List<Movie>();

        public void Run(string csvPath)
        {
            _allMovies = MovieLoader.LoadCsv(csvPath);

            // Insert initial data (first N movies) into each list for demonstration
            int initialInsert = Math.Min(20, _allMovies.Count); // keep limited so console output remains readable
            for (int i = 0; i < initialInsert; i++)
            {
                var m = _allMovies[i];
                _singly.Insert(m);
                _doubly.Insert(m);
                _circular.Insert(m);
            }

            _view.ShowMessage($"Inserted first {initialInsert} movies into each list.");

            // Interactive menu
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- MAIN MENU ---");
                Console.WriteLine("1) Operate Singly Linked List");
                Console.WriteLine("2) Operate Doubly Linked List");
                Console.WriteLine("3) Operate Circular Linked List");
                Console.WriteLine("4) Show Top-rated movies by year range");
                Console.WriteLine("0) Exit");
                Console.Write("Choose option: ");
                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": HandleSingly(); break;
                    case "2": HandleDoubly(); break;
                    case "3": HandleCircular(); break;
                    case "4": TopRatedMenu(); break;
                    case "0": running = false; break;
                    default: _view.ShowMessage("Invalid option."); break;
                }
            }

            _view.ShowMessage("Exiting. Goodbye!");
        }

        private void HandleSingly()
        {
            while (true)
            {
                Console.WriteLine("\n--- SINGLY MENU ---");
                Console.WriteLine("1 Insert  2 Update  3 Delete  4 Traverse  5 Reverse  0 Back");
                Console.Write("Choice: ");
                var c = Console.ReadLine()?.Trim();
                if (c == "0") break;
                switch (c)
                {
                    case "1":
                        var toInsert = ReadMovieFromUser();
                        _singly.Insert(toInsert);
                        _view.ShowMessage("Inserted into singly list.");
                        break;
                    case "2":
                        Console.Write("Enter Id to update: ");
                        if (int.TryParse(Console.ReadLine(), out int upId))
                        {
                            var updated = ReadMovieFromUser(upId);
                            var ok = _singly.Update(upId, updated);
                            _view.ShowMessage(ok ? "Updated." : "Not found.");
                        }
                        break;
                    case "3":
                        Console.Write("Enter Id to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int delId))
                        {
                            var ok = _singly.Delete(delId);
                            _view.ShowMessage(ok ? "Deleted." : "Not found.");
                        }
                        break;
                    case "4":
                        _view.ShowList("Singly Traversal", _singly.Traverse());
                        break;
                    case "5":
                        _singly.ReverseInPlace();
                        _view.ShowMessage("Singly list reversed in-place.");
                        break;
                    default:
                        _view.ShowMessage("Invalid option.");
                        break;
                }
            }
        }

        private void HandleDoubly()
        {
            while (true)
            {
                Console.WriteLine("\n--- DOUBLY MENU ---");
                Console.WriteLine("1 Insert  2 Update  3 Delete  4 Traverse Forward  5 Traverse Backward  6 Reverse  0 Back");
                Console.Write("Choice: ");
                var c = Console.ReadLine()?.Trim();
                if (c == "0") break;
                switch (c)
                {
                    case "1":
                        var toInsert = ReadMovieFromUser();
                        _doubly.Insert(toInsert);
                        _view.ShowMessage("Inserted into doubly list.");
                        break;
                    case "2":
                        Console.Write("Enter Id to update: ");
                        if (int.TryParse(Console.ReadLine(), out int upId))
                        {
                            var updated = ReadMovieFromUser(upId);
                            var ok = _doubly.Update(upId, updated);
                            _view.ShowMessage(ok ? "Updated." : "Not found.");
                        }
                        break;
                    case "3":
                        Console.Write("Enter Id to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int delId))
                        {
                            var ok = _doubly.Delete(delId);
                            _view.ShowMessage(ok ? "Deleted." : "Not found.");
                        }
                        break;
                    case "4":
                        _view.ShowList("Doubly Forward", _doubly.TraverseForward());
                        break;
                    case "5":
                        _view.ShowList("Doubly Backward", _doubly.TraverseBackward());
                        break;
                    case "6":
                        _doubly.ReverseInPlace();
                        _view.ShowMessage("Doubly list reversed in-place.");
                        break;
                    default:
                        _view.ShowMessage("Invalid option.");
                        break;
                }
            }
        }

        private void HandleCircular()
        {
            while (true)
            {
                Console.WriteLine("\n--- CIRCULAR MENU ---");
                Console.WriteLine("1 Insert  2 Update  3 Delete  4 Traverse  5 Reverse  0 Back");
                Console.Write("Choice: ");
                var c = Console.ReadLine()?.Trim();
                if (c == "0") break;
                switch (c)
                {
                    case "1":
                        var toInsert = ReadMovieFromUser();
                        _circular.Insert(toInsert);
                        _view.ShowMessage("Inserted into circular list.");
                        break;
                    case "2":
                        Console.Write("Enter Id to update: ");
                        if (int.TryParse(Console.ReadLine(), out int upId))
                        {
                            var updated = ReadMovieFromUser(upId);
                            var ok = _circular.Update(upId, updated);
                            _view.ShowMessage(ok ? "Updated." : "Not found.");
                        }
                        break;
                    case "3":
                        Console.Write("Enter Id to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int delId))
                        {
                            var ok = _circular.Delete(delId);
                            _view.ShowMessage(ok ? "Deleted." : "Not found.");
                        }
                        break;
                    case "4":
                        _view.ShowList("Circular Traversal", _circular.Traverse());
                        break;
                    case "5":
                        _circular.ReverseInPlace();
                        _view.ShowMessage("Circular list reversed in-place.");
                        break;
                    default:
                        _view.ShowMessage("Invalid option.");
                        break;
                }
            }
        }

        private void TopRatedMenu()
        {
            Console.Write("Start year: ");
            if (!int.TryParse(Console.ReadLine(), out int s)) { _view.ShowMessage("Invalid year."); return; }
            Console.Write("End year: ");
            if (!int.TryParse(Console.ReadLine(), out int e)) { _view.ShowMessage("Invalid year."); return; }
            Console.Write("How many top? (default 5): ");
            int top = 5;
            var topInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(topInput)) int.TryParse(topInput, out top);

            var results = MovieLoader.TopRated(_allMovies, s, e, top);
            _view.ShowList($"Top {top} Rated Movies ({s}-{e})", results);
        }

        private Movie ReadMovieFromUser(int? presetId = null)
        {
            int id;
            if (presetId != null) id = presetId.Value;
            else
            {
                Console.Write("Id (int): ");
                while (!int.TryParse(Console.ReadLine(), out id)) Console.Write("Invalid id. Enter integer: ");
            }

            Console.Write("Title: ");
            var title = Console.ReadLine() ?? string.Empty;
            Console.Write("Genre: ");
            var genre = Console.ReadLine() ?? string.Empty;
            Console.Write("Year (int): ");
            int year = 0; while (!int.TryParse(Console.ReadLine(), out year)) Console.Write("Invalid. Year: ");
            Console.Write("Rating (0-10): ");
            double rating = 0; while (!double.TryParse(Console.ReadLine(), out rating)) Console.Write("Invalid. Rating: ");

            return new Movie { Id = id, Title = title, Genre = genre, Year = year, Rating = rating };
        }
    }
}
