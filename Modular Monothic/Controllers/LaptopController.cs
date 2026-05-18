using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ModularLLaptop.Service;
using ModularProduct.Service;

namespace Modular_Monothic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaptopController : ControllerBase
    {
        private readonly LaptopService _laptopService;
        public LaptopController(LaptopService service)
        {
            _laptopService = service;
        }
        [HttpGet("Laptop")]
        public IActionResult GetAll()
        {
            var laptops = _laptopService.GetAll();
            return Ok(laptops);
        }
    }
}
