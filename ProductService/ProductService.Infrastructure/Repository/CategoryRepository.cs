using Microsoft.EntityFrameworkCore;
using ProductDomain;
using ProductInfrastructure.Context;
using ProductInfrastructure.Interfaces;

namespace ProductInfrastructure.Repository
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ProductDbContext context) : base(context) { }

        public async Task<Category?> GetCategoryWithProductsAsync(int id)
        {
            return await _context.Categories
                                 .Include(c => c.Products)
                                 .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
