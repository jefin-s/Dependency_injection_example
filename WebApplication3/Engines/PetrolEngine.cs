using WebApplication3.Interfaces;

namespace WebApplication3.Engines
{
    public class PetrolEngine:IEngine
    {
        public void start()
        {
            Console.WriteLine("Petrol engine is started ");
        }
    }

}
