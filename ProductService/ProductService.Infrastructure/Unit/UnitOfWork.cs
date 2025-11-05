using ProductInfrastructure.Context;
using ProductInfrastructure.Interfaces;

namespace ProductInfrastructure.Unit
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ProductDbContext _context;

        public IProductRepository Products { get; }
        public ICategoryRepository Categories { get; }

        public UnitOfWork(ProductDbContext context, IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _context = context;
            Products = productRepository;
            Categories = categoryRepository;
        }

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }

}
