using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.services;

namespace PublishingHouse.Controllers.API;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController()
    {
       // _productService = productService ?? throw new ArgumentNullException(nameof(productService));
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

    [HttpGet]
    [Route("test{Id:int}")]
    public int test(int id)
    {
        return 1;
    }

    [HttpPost]
    public IActionResult Create([FromBody] Product product)
    {
        try
        {
            var productId = _productService.Create(product);
            return CreatedAtAction(nameof(GetById), new { id = productId }, product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (SqlException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("{id:int}/publish")]
    public IActionResult Publish(int id)
    {
        try
        {
            _productService.Publish(id);
            return NoContent();
        }
        catch (SqlException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:int}/archive")]
    public IActionResult Archive(int id)
    {
        try
        {
            _productService.Archive(id);
            return NoContent();
        }
        catch(SqlException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
