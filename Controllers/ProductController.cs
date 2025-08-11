using Microsoft.AspNetCore.Mvc;
using Application.Interfaces;

namespace DotNetArchitectureSample.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_service.GetAllProducts());
    }
}