using AutoMapper;
using MediatR;
using ProductInfrastructure.Interfaces;
using ProductService.Domain;

namespace ProductApplication.Commands
{
    public class CreateProductHandler : IRequestHandler<CreateProductCommand, int>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateProductHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;

        }

        public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            int productId = 0;

            await _unitOfWork.Products.ExecuteTransactionAsync(async () =>
            {
                var product = _mapper.Map<Product>(request);

                await _unitOfWork.Products.AddAsync(product);
                await _unitOfWork.SaveAsync();

                productId = product.Id;
            });

            return productId;
        }

    }

}
