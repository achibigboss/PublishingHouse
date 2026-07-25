using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PublishingHouse.Services.Interfaces.services;

namespace PublishingHouse.API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
        }

        [HttpGet]
        [Route("test")]
        public int test()
        {
            return 1;
        }

        [HttpGet]
        [Route("GetById/{Id:int}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var product = _productService.GetByIdWithAuthors(id);
                return Ok(product);
            }
            catch (SqlException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
