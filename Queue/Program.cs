using System;
using QueueApp.Controller;

namespace QueueApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\priyadharshini.arula\Desktop\LearnDSA\Queue\Data\twcs.csv"; // change path
            var controller = new QueueController(filePath);
            controller.Run();
        }
    }
}