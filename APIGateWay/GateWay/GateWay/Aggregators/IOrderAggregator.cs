using GateWay.DTOs;

namespace GateWay.Aggregators
{
    public interface IOrderAggregator
    {
        Task<OrderWithProductsDto> GetOrderWithProductsAsync(int orderId);
    }

}
