using AutoMapper;
using MediatR;
using OrderAPI.GRPC; // namespace الـ gRPC client
using OrderApplication.Interfaces;
using OrderDomain.Mediators;

namespace OrderDomain.Commands
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ProductGrpcClient _productGrpcClient;

        public CreateOrderHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ProductGrpcClient productGrpcClient)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _productGrpcClient = productGrpcClient;
        }

        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {

            var productDetailsTasks = request.Items.Select(async item =>
            {
                var product = await _productGrpcClient.GetProductByIdAsync(item.ProductId);
                if (product == null)
                    throw new Exception($"Product with ID {item.ProductId} not found.");

                var updatedItem = item with { UnitPrice = product.Price };
                return item;
            });

            var updatedItems = await Task.WhenAll(productDetailsTasks);

            // Mapping
            var order = _mapper.Map<Domain.Order>(request);

            order.Items = updatedItems.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList();

            order.OrderDate = DateTime.UtcNow;
            order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveAsync();

            return order.Id;
        }
    }
}
