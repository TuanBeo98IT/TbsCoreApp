using AutoMapper;
using AutoMapper.QueryableExtensions;
using TbsCoreApp.Application.Interfaces;
using TbsCoreApp.Application.ViewModels.Product;
using TbsCoreApp.Data.IRepositories;

namespace TbsCoreApp.Application.Implementation
{
    public class ProductService : IProductService
    {
        private IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }

        public List<ProductViewModel> GetAll()
        {
            return _productRepository.FindAll(x => x.ProductCategory).ProjectTo<ProductViewModel>(_mapper.ConfigurationProvider).ToList();
        }
    }
}