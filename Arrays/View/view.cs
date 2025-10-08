using System;
using System.Collections.Generic;
using TitanicMVC.Models;

namespace TitanicMVC.Views
{
    public class PassengerView
    {
        public void ShowAll(List<Passenger> list)
        {
            Console.WriteLine("\n--- PASSENGER LIST ---");
            foreach (var p in list)
                Console.WriteLine($"{p.PassengerId,3} | {p.Name,-25} | {p.Sex,-6} | Age: {p.Age,4} | Class: {p.Pclass} | Fare: {p.Fare,7:F2} | Survived: {p.Survived}");
        }

        public void ShowPassenger(Passenger p)
        {
            if (p == null) Console.WriteLine("❌ Passenger not found!");
            else
                Console.WriteLine($"\n✅ Found: {p.Name} | Age: {p.Age} | Fare: {p.Fare:F2} | Survived: {(p.Survived == 1 ? "Yes" : "No")}");
        }

        public void ShowFrequency(IEnumerable<(int Pclass, string Sex, int Total, int Survived, double Rate)> data)
        {
            Console.WriteLine("\n--- FREQUENCY ANALYSIS (Class & Gender) ---");
            Console.WriteLine("Pclass | Sex     | Total | Survived | Rate (%)");
            Console.WriteLine("-----------------------------------------------");
            foreach (var g in data)
                Console.WriteLine($"{g.Pclass,6} | {g.Sex,-7} | {g.Total,5} | {g.Survived,8} | {g.Rate,7:F2}");
        }

        public void Show1DArray(double[] arr)
        {
            Console.WriteLine("\n--- 1D Array (Ages Top 5) ---");
            foreach (var a in arr) Console.Write(a + "  ");
            Console.WriteLine();
        }

        public void Show2DArray(string[,] arr)
        {
            Console.WriteLine("\n--- 2D Array (Top 5) ---");
            for (int i = 0; i < arr.GetLength(0); i++)
                Console.WriteLine($"{arr[i, 0],-20} | {arr[i, 1],-6} | {arr[i, 2]}");
        }

        public void ShowJaggedArray(string[][] arr)
        {
            Console.WriteLine("\n--- Jagged Array (Top 5) ---");
            foreach (var row in arr)
                Console.WriteLine($"{row[0],-20} | {row[1],-6} | {row[2]}");
        }
    }
}
