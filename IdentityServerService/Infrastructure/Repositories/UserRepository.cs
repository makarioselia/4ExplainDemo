using Application.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : BaseRepository<ApplicationUser>, IUserRepository
    {
        public UserRepository(AppIdentityDbContext context) : base(context)
        {
        }

        public async Task<ApplicationUser?> GetByUserIdAsync(string id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<ApplicationUser?> FindByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public new async Task AddAsync(ApplicationUser user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task RemoveUser(ApplicationUser user)
        {
            await Delete(user);

        }

        public async Task UpdateUser(ApplicationUser user)
        {
            await Update(user);
        }
    }

}
