    using WebApplication3.Interfaces;

    namespace WebApplication3.Models
    {
        public class Car
        {

            private IEngine engine;

            public Car(IEngine e)
            {
          this.engine = e;
            }

            public string  drive()
            {
                engine.start();
                return "car is driving";
            }
        }
    }

//Controller needs Car
//        ↓
//Car needs IEngine
//        ↓
//DI container creates PetrolEngine
//        ↓
//Injects PetrolEngine → Car
//        ↓
//Injects Car → Controller
