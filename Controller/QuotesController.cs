using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RandomQuoteApi.Data;
using RandomQuoteApi.Models;

namespace RandomQuoteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public QuotesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<QuoteDto>>> GetQuotes([FromQuery] string? category)
        {
            var query = _context.Quotes
                .Include(q => q.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(q => q.Category.Name == category);
            }

            var result = await query.Select(q => new QuoteDto
            {
                Id = q.Id,
                Text = q.Text,
                Author = q.Author,
                Category = q.Category.Name
            }).ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<QuoteDto>> CreateQuote([FromBody] CreateQuoteDto dto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Name == dto.Category);

            if (category == null)
                return BadRequest("Category does not exist.");

            var quote = new Quote
            {
                Text = dto.Text,
                Author = dto.Author,
                CategoryId = category.Id
            };

            _context.Quotes.Add(quote);
            await _context.SaveChangesAsync();

            return Ok(new QuoteDto
            {
                Id = quote.Id,
                Text = quote.Text,
                Author = quote.Author,
                Category = category.Name
            });
        }
    }
}