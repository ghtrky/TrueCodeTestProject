using Data.DbEntities;

namespace Data.DbRepositories.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByNameAsync(string name, CancellationToken ct = default);
    Task<User> CreateAsync(User user, CancellationToken ct = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
}
