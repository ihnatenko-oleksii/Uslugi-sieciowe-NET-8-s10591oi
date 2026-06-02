using Microsoft.AspNetCore.Mvc;
using TravelQuotesApi_Oleksii.Interfaces;
using TravelQuotesApi_Oleksii.Models;

namespace TravelQuotesApi_Oleksii.Controllers;

[Route("api/[controller]")]
[ApiController]
public class QuotesController : ControllerBase
{
    private readonly IRepository<Quote> _repository;

    public QuotesController(IRepository<Quote> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Quote>>> GetQuotes()
    {
        var quotes = await _repository.GetAllAsync();
        return Ok(quotes);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Quote>> GetQuote(int id)
    {
        var quote = await _repository.GetByIdAsync(id);
        if (quote is null)
        {
            return NotFound();
        }

        return Ok(quote);
    }

    [HttpPost]
    public async Task<ActionResult<Quote>> PostQuote(Quote quote)
    {
        await _repository.CreateAsync(quote);
        return CreatedAtAction(nameof(GetQuote), new { id = quote.Id }, quote);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutQuote(int id, Quote quote)
    {
        if (id != quote.Id)
        {
            return BadRequest();
        }

        var existingQuote = await _repository.GetByIdAsync(id);
        if (existingQuote is null)
        {
            return NotFound();
        }

        await _repository.UpdateAsync(quote);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteQuote(int id)
    {
        var existingQuote = await _repository.GetByIdAsync(id);
        if (existingQuote is null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(id);
        return NoContent();
    }
}
