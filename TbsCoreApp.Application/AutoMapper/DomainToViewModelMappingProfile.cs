using AutoMapper;
using TbsCoreApp.Application.ViewModels.Product;
using TbsCoreApp.Application.ViewModels.System;
using TbsCoreApp.Data.Entities;

namespace TbsCoreApp.Application.AutoMapper
{
    public class DomainToViewModelMappingProfile : Profile
    {
        public DomainToViewModelMappingProfile()
        {
            CreateMap<ProductCategory, ProductCategoryViewModel>();
            CreateMap<Function, FunctionViewModel>();
        }
    }
}