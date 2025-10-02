using Microsoft.AspNetCore.Mvc;

namespace HotelBooking.API.Controllers
{
    [ApiController]
    [Route("[controller]")] // /hotels
    public class HotelsController:ControllerBase
    {
        public HotelsController()
        {
            
        }
        [HttpGet]
        public IActionResult GetRooms()
        {
            return Ok("Hello from hotels controller");
        }
    }
}
