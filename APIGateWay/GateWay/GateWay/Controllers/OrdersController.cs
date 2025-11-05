using GateWay.Aggregators;
using Microsoft.AspNetCore.Mvc;

namespace GateWay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderAggregator _aggregator;

        public OrdersController(IOrderAggregator aggregator)
        {
            _aggregator = aggregator;
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderWithProducts(int orderId)
        {
            var result = await _aggregator.GetOrderWithProductsAsync(orderId);
            return Ok(result);
        }
    }
}
