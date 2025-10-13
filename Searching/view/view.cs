using System;
using TitanicSearchMVC.Model;

namespace TitanicSearchMVC.View
{
    public class PassengerView
    {
        public void ShowMenu()
        {
            Console.WriteLine("=== Titanic Search (MVC) ===");
            Console.WriteLine("1. Load Data");
            Console.WriteLine("2. Linear Search by Age");
            Console.WriteLine("3. Binary Search by Age");
            Console.WriteLine("4. Jump Search by Age");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
        }

        public void DisplayPassenger(Passenger? passenger)
        {
            if (passenger == null)
            {
                Console.WriteLine("Passenger not found!");
                return;
            }

            Console.WriteLine($"Found Passenger:");
            Console.WriteLine($"ID: {passenger.PassengerId}");
            Console.WriteLine($"Name: {passenger.Name}");
            Console.WriteLine($"Sex: {passenger.Sex}");
            Console.WriteLine($"Age: {passenger.Age}");
            Console.WriteLine($"Survived: {(passenger.Survived == "1" ? "Yes" : "No")}");
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public double GetSearchAge()
        {
            Console.Write("Enter Age to search: ");
            string? input = Console.ReadLine();

            if (double.TryParse(input, out double age))
                return age;

            Console.WriteLine("Invalid input. Defaulting age to 0.");
            return 0;
        }
    }
}
