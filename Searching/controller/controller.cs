using System;
using TitanicSearchMVC.Model;
using TitanicSearchMVC.View;

namespace TitanicSearchMVC.Controller
{
    public class PassengerController
    {
        private PassengerModel _model;
        private PassengerView _view;

        public PassengerController(PassengerModel model, PassengerView view)
        {
            _model = model;
            _view = view;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                _view.ShowMenu();
                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        _model.LoadData("Data/titanic.csv");
                        _view.ShowMessage("Data loaded and sorted by Age.");
                        break;

                    case "2":
                        double ageL = _view.GetSearchAge();
                        var resultL = _model.LinearSearch(ageL);
                        _view.DisplayPassenger(resultL);
                        break;

                    case "3":
                        double ageB = _view.GetSearchAge();
                        var resultB = _model.BinarySearch(ageB);
                        _view.DisplayPassenger(resultB);
                        break;

                    case "4":
                        double ageJ = _view.GetSearchAge();
                        var resultJ = _model.JumpSearch(ageJ);
                        _view.DisplayPassenger(resultJ);
                        break;

                    case "5":
                        running = false;
                        _view.ShowMessage("Exiting program...");
                        break;

                    default:
                        _view.ShowMessage("Invalid option, try again!");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}
