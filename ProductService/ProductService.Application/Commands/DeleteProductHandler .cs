using MediatR;
using ProductInfrastructure.Interfaces;

namespace ProductApplication.Commands
{
    public class DeleteProductHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            bool isDeleted = false;
            await _unitOfWork.Products.ExecuteTransactionAsync(async () =>
            {
                var product = await _unitOfWork.Products.GetByIdAsync(request.Id);
                if (product == null) return;

                _unitOfWork.Products.Delete(product);
                await _unitOfWork.SaveAsync();

                isDeleted = true;
            });

            return isDeleted;
        }
    }

}
