using Domain;

namespace Application.Interfaces
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> GetByUserIdAsync(string id);
        Task<ApplicationUser?> FindByEmailAsync(string email);
        Task AddAsync(ApplicationUser user);
        Task UpdateUser(ApplicationUser user);
        Task RemoveUser(ApplicationUser user);
    }
}
