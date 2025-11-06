using ProductInfrastructure.Context;
using ProductInfrastructure.Interfaces;
using ProductService.Domain;

namespace ProductInfrastructure.Repository
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(ProductDbContext context) : base(context) { }




    }

}
