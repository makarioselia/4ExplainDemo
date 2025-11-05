using MediatR;
using ProductInfrastructure.DTOS;

namespace ProductApplication.Queries
{
    public class GetAllProductsQuery : IRequest<IEnumerable<ProductDto>>
    {
    }

}
