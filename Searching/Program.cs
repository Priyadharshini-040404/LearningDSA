using TitanicSearchMVC.Model;
using TitanicSearchMVC.View;
using TitanicSearchMVC.Controller;

namespace TitanicSearchMVC
{
    class Program
    {
        static void Main(string[] args)
        {
            PassengerModel model = new PassengerModel();
            PassengerView view = new PassengerView();
            PassengerController controller = new PassengerController(model, view);

            controller.Run();
        }
    }
}
