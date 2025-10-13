using System;

namespace MVCExample.View
{
    // 👁️ VIEW: Display Layer
    public class MathView
    {
        public void ShowMenu()
        {
            Console.WriteLine("=== MVC Example: Factorial & Tower of Hanoi ===");
            Console.WriteLine("1. Calculate Factorial");
            Console.WriteLine("2. Solve Tower of Hanoi");
            Console.WriteLine("3. Exit");
            Console.Write("Choose an option: ");
        }

        public void ShowFactorialResult(int n, long result)
        {
            Console.WriteLine($"Factorial of {n} is: {result}");
        }

        public void PromptFactorialInput()
        {
            Console.Write("Enter number for factorial: ");
        }

        public void PromptHanoiInput()
        {
            Console.Write("Enter number of disks: ");
        }

        public void ShowExit()
        {
            Console.WriteLine("Exiting program... Thank you!");
        }
    }
}
