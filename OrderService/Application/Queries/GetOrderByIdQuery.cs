using MediatR;
using OrderInfrastructure.DTOS;

namespace OrderInfrastructure.Queries
{
    public record GetOrderByIdQuery(int OrderId) : IRequest<OrderDto>;

}
