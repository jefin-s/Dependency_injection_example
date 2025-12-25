using WebApplication3.Interfaces;

namespace WebApplication3.Engines
{
    public class ElectricalEngine:IEngine
    {
        public void start()
        {
            Console.WriteLine("Electric car is started ");
        }
    }
}
