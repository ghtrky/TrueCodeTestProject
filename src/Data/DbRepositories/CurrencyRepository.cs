using Data.DbEntities;
using Data.DbRepositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.DbRepositories;

public class CurrencyRepository : ICurrencyRepository
{
    private readonly AppDbContext _context;

    public CurrencyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Currency?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _context.Currencies.FirstOrDefaultAsync(
            x => x.Id == id, 
            ct);

    public async Task<List<Currency>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        => await _context.Currencies
            .Where(c => _context.UserFavorites.Any(f => f.UserId == userId && f.CurrencyId == c.Id))
            .ToListAsync(ct);

    public async Task UpsertAsync(Currency currency, CancellationToken cancellationToken)
    {
        var existing = await _context.Currencies.FirstOrDefaultAsync(
            x => x.ExternalId == currency.ExternalId, 
            cancellationToken);

        if (existing != null)
        {
            existing.Name = currency.Name;
            existing.Rate = currency.Rate;
            _context.Currencies.Update(existing);
        }
        else
        {
            await _context.Currencies.AddAsync(currency, cancellationToken);
        }
        await _context.SaveChangesAsync(cancellationToken);
    }
}
