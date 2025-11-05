using OrderApplication.Interfaces;

namespace OrderInfrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly OrderDbContext _context;
        public IOrderRepository Orders { get; }

        public UnitOfWork(OrderDbContext context, IOrderRepository orderRepository)
        {
            _context = context;
            Orders = orderRepository;
        }

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }

}
