using Microsoft.EntityFrameworkCore;
using TravelQuotesApi_Oleksii.Data;
using TravelQuotesApi_Oleksii.Interfaces;
using TravelQuotesApi_Oleksii.Models;

namespace TravelQuotesApi_Oleksii.Repositories;

public class QuoteRepository : IRepository<Quote>
{
    private readonly ApplicationDbContext _context;

    public QuoteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Quote>> GetAllAsync()
    {
        return await _context.Quotes.AsNoTracking().ToListAsync();
    }

    public async Task<Quote?> GetByIdAsync(int id)
    {
        return await _context.Quotes.AsNoTracking().FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task CreateAsync(Quote entity)
    {
        await _context.Quotes.AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Quote entity)
    {
        _context.Quotes.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var quote = await _context.Quotes.FindAsync(id);
        if (quote is null)
        {
            return;
        }

        _context.Quotes.Remove(quote);
        await _context.SaveChangesAsync();
    }
}
