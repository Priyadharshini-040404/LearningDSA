using System;
using TitanicMVC.Models;
using TitanicMVC.Views;

namespace TitanicMVC.Controllers
{
    public class PassengerController
    {
        private PassengerModel model;
        private PassengerView view;

        public PassengerController(PassengerModel model, PassengerView view)
        {
            this.model = model;
            this.view = view;
        }

        public void Run()
        {
            model.LoadData("Data/titanic.csv");

            // --- Top 5 arrays ---
            view.Show1DArray(model.Top5Ages1D());
            view.Show2DArray(model.Top5_2DArray());
            view.ShowJaggedArray(model.Top5JaggedArray());

            // --- Search ---
            Console.Write("\nEnter name to search (Linear): ");
            string name = Console.ReadLine();
            view.ShowPassenger(model.LinearSearchByName(name));

            Console.Write("\nEnter Passenger ID to search (Binary): ");
            if (int.TryParse(Console.ReadLine(), out int id))
                view.ShowPassenger(model.BinarySearchById(id));

            // --- Top 10 Sorting ---
            Console.WriteLine("\n--- Top 10 Sorted by Age ---");
            view.ShowAll(model.Top10SortedByAge());

            Console.WriteLine("\n--- Top 10 Sorted by Fare ---");
            view.ShowAll(model.Top10SortedByFare());

            Console.WriteLine("\n--- Top 10 Sorted by Survival ---");
            view.ShowAll(model.Top10SortedBySurvival());

            // --- Frequency Analysis ---
            view.ShowFrequency(model.FrequencyAnalysis());
        }
    }
}
