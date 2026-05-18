using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ModularProduct.Models;
using ModularProduct.Service;

namespace Modular_Monothic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;
        public ProductsController(ProductService service)
        {
            _productService = service;
        }
        [HttpGet]
        public IActionResult Get() => Ok(_productService.GetAll());
    }
}
