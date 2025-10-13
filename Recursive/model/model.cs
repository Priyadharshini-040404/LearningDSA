using System;

namespace MVCExample.Model
{
    // 🧠 MODEL: Logic Layer
    public class MathModel
    {
        // Factorial Logic
        public long Factorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;
            return n * Factorial(n - 1);
        }

        // Tower of Hanoi Logic
        public void TowerOfHanoi(int n, char fromRod, char toRod, char auxRod)
        {
            if (n == 1)
            {
                Console.WriteLine($"Move disk 1 from {fromRod} to {toRod}");
                return;
            }

            TowerOfHanoi(n - 1, fromRod, auxRod, toRod);
            Console.WriteLine($"Move disk {n} from {fromRod} to {toRod}");
            TowerOfHanoi(n - 1, auxRod, toRod, fromRod);
        }
    }
}
