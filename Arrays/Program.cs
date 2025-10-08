using TitanicMVC.Controllers;
using TitanicMVC.Models;
using TitanicMVC.Views;

namespace TitanicMVC
{
    class Program
    {
        static void Main()
        {
            PassengerModel model = new PassengerModel();
            PassengerView view = new PassengerView();
            PassengerController controller = new PassengerController(model, view);

            controller.Run();
        }
    }
}
