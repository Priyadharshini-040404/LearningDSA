using MVCExample.Model;
using MVCExample.View;
using MVCExample.Controller;

namespace MVCExample
{
    class Program
    {
        static void Main(string[] args)
        {
            MathModel model = new MathModel();
            MathView view = new MathView();
            MathController controller = new MathController(model, view);

            controller.Run();
        }
    }
}
