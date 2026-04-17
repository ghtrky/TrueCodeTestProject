using Data.DbEntities;

namespace Data.DbRepositories.Interfaces
{
    public interface ICurrencyRepository
    {
        Task<Currency?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<Currency>> GetByUserIdAsync(int userId, CancellationToken ct = default);
        Task UpsertAsync(Currency currency, CancellationToken ct = default);
    }

}
