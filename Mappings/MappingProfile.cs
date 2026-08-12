using AutoMapper;
using First_API.Models;
using First_API.ViewModels;

namespace First_API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductViewModel>();
            CreateMap<Supplier, SupplierViewModel>();
        }
    }
}
