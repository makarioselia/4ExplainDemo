using GateWay.DTOs;
using OrderAPI.Proto;
using ProductAPI.Proto;


namespace GateWay.Aggregators
{
    public class OrderAggregator : IOrderAggregator
    {
        private readonly OrderGrpcService.OrderGrpcServiceClient _orderClient;
        private readonly ProductGrpcService.ProductGrpcServiceClient _productClient;

        public OrderAggregator(
            OrderGrpcService.OrderGrpcServiceClient orderClient,
            ProductGrpcService.ProductGrpcServiceClient productClient)
        {
            _orderClient = orderClient;
            _productClient = productClient;
        }

        public async Task<OrderWithProductsDto> GetOrderWithProductsAsync(int orderId)
        {
            // 1️⃣ جلب الأوردر
            var orderResponse = await _orderClient.GetOrderByIdAsync(new GetOrderRequest { OrderId = orderId });

            // 2️⃣ جلب بيانات المنتجات بشكل Parallel
            var productTasks = orderResponse.Items.Select(async item =>
            {
                var product = await _productClient.GetProductByIdAsync(new GetProductRequest { ProductId = item.ProductId });
                return new OrderItemDto
                {
                    ProductId = item.ProductId,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = item.Quantity
                };
            });

            var items = await Task.WhenAll(productTasks);

            // 3️⃣ تجهيز DTO موحد
            return new OrderWithProductsDto
            {
                OrderId = orderResponse.OrderId,
                UserId = orderResponse.UserId,
                Items = items.ToList()
            };
        }

    }
}