using Microsoft.AspNetCore.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarController:ControllerBase

    {

        //Declares a private field to hold the Car object
        private readonly Car car;

        public  CarController (Car carobj)

        {
            this.car=carobj;
        }
        [HttpGet("drive")]
        public string Drive()
        {
            return car.drive();
        }
    }
}
