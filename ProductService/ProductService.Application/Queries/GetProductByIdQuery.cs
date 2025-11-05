using MediatR;
using ProductInfrastructure.DTOS;

namespace ProductApplication.Queries
{
    public class GetProductByIdQuery : IRequest<ProductDto>
    {
        public int ProductId { get; set; }

        public GetProductByIdQuery(int productId)
        {
            ProductId = productId;
        }
    }

}
