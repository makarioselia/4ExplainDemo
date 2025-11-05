using MediatR;

namespace OrderDomain.Mediators
{
    public record CreateOrderCommand(string UserId, List<OrderItemDto> Items) : IRequest<int>;

    public record OrderItemDto(int ProductId, int Quantity, double UnitPrice);

}
