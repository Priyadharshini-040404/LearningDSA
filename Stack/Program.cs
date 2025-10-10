using StackApp.Controller;

namespace StackApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\priyadharshini.arula\Desktop\LearnDSA\Stack\Data\sp500_stocks.csv";
            var controller = new StackController();
            controller.Run(filePath);
        }
    }
}