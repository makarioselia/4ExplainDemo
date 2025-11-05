using Microsoft.EntityFrameworkCore;
using ProductInfrastructure.Context;
using ProductInfrastructure.Interfaces;
using ProductService.Domain;

namespace ProductInfrastructure.Repository
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(ProductDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _context.Products
                                 .Where(p => p.CategoryId == categoryId)
                                 .ToListAsync();
        }


    }

}
