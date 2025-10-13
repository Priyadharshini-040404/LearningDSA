using System;
using MVCExample.Model;
using MVCExample.View;

namespace MVCExample.Controller
{
    // 🎮 CONTROLLER: Bridge between Model and View
    public class MathController
    {
        private MathModel _model;
        private MathView _view;

        public MathController(MathModel model, MathView view)
        {
            _model = model;
            _view = view;
        }

        public void Run()
        {
            while (true)
            {
                _view.ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _view.PromptFactorialInput();
                        int n = int.Parse(Console.ReadLine());
                        long result = _model.Factorial(n);
                        _view.ShowFactorialResult(n, result);
                        break;

                    case "2":
                        _view.PromptHanoiInput();
                        int disks = int.Parse(Console.ReadLine());
                        Console.WriteLine("Steps to solve Tower of Hanoi:");
                        _model.TowerOfHanoi(disks, 'A', 'C', 'B');
                        break;

                    case "3":
                        _view.ShowExit();
                        return;

                    default:
                        Console.WriteLine("Invalid option, try again!");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}
