using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PublishingHouse.DTO;
using PublishingHouse.Services.Interfaces.services;

namespace PublishingHouse.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService ?? throw new ArgumentNullException(nameof(authorService));
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var author = _authorService.GetById(id);
            return Ok(author);
        }
        catch (SqlException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{id:int}/books")]
    public IActionResult GetByIdWithBooks(int id)
    {
        try
        {
            var author = _authorService.GetByIdWithBooks(id);
            return Ok(author);
        }
        catch (SqlException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost]
    public IActionResult Create([FromBody] Author author)
    {
        try
        {
            var authorId = _authorService.Create(author);
            return CreatedAtAction(nameof(GetById), new { id = authorId }, author);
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

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Author author)
    {
        try
        {
            if (id != author.AuthorId)
                return BadRequest("Route id and body AuthorId must match.");

            _authorService.Update(author);
            return NoContent();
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

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            _authorService.Delete(id);
            return NoContent();
        }
        catch (SqlException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost("{id:int}/books/{productId:int}")]
    public IActionResult AddBook(int id, int productId)
    {
        try
        {
            _authorService.AddBook(id, productId);
            return NoContent();
        }
        catch (SqlException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id:int}/books/{productId:int}")]
    public IActionResult RemoveBook(int id, int productId)
    {
        try
        {
            _authorService.RemoveBook(id, productId);
            return NoContent();
        }
        catch (SqlException ex)
        {
            return NotFound(ex.Message);
        }
    }
}