using Grpc.Core;
using MediatR;
using OrderInfrastructure.Queries;

namespace OrderAPI.Proto
{
    public class OrderGrpcServiceImpl : OrderGrpcService.OrderGrpcServiceBase
    {
        private readonly IMediator _mediator;

        public OrderGrpcServiceImpl(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GetOrderResponse> GetOrderById(GetOrderRequest request, ServerCallContext context)
        {
            var orderDto = await _mediator.Send(new GetOrderByIdQuery(request.OrderId));

            if (orderDto == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Order not found"));

            var response = new GetOrderResponse
            {
                OrderId = orderDto.Id,
                UserId = orderDto.UserId
            };

            foreach (var item in orderDto.Items)
            {
                response.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                });
            }

            return response;
        }
    }
}
