using AutoMapper;
using ProductInfrastructure.DTOS;
using ProductService.Domain;

namespace ProductApplication.Commands
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<CreateProductCommand, Product>();
            CreateMap<UpdateProductCommand, Product>();

            CreateMap<Product, ProductDto>();
        }
    }
}
