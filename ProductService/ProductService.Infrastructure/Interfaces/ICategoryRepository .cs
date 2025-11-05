using ProductDomain;

namespace ProductInfrastructure.Interfaces
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<Category?> GetCategoryWithProductsAsync(int id);
    }

}
