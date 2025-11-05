using AutoMapper;
using MediatR;
using ProductInfrastructure.Interfaces;

namespace ProductApplication.Commands
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateProductHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.Products.GetByIdAsync(request.Id);
            if (existing == null) return false;

            bool updated = false;

            await _unitOfWork.Products.ExecuteTransactionAsync(async () =>
            {
                _mapper.Map(request, existing);
                _unitOfWork.Products.Update(existing);
                await _unitOfWork.SaveAsync();
                updated = true;
            });

            return updated;
        }
    }

}