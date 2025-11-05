using Grpc.Core;
using MediatR;
using ProductAPI.Proto;
using ProductApplication.Queries;

namespace ProductAPI.GRPC
{
    public class ProductGrpcServiceImpl : ProductGrpcService.ProductGrpcServiceBase
    {
        private readonly IMediator _mediator;

        public ProductGrpcServiceImpl(IMediator mediator)
        {
            _mediator = mediator;
        }


        public override async Task<GetProductResponse> GetProductById(GetProductRequest request, ServerCallContext context)
        {

            var productDto = await _mediator.Send(new GetProductByIdQuery(request.ProductId));

            if (productDto == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Product not found"));

            return new GetProductResponse
            {
                ProductId = productDto.Id,
                Name = productDto.Name,
                Price = productDto.Price
            };
        }
    }

}
