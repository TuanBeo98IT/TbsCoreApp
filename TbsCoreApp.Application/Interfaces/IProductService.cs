using TbsCoreApp.Application.ViewModels.Product;
using TbsCoreApp.Utilities.Dtos;

namespace TbsCoreApp.Application.Interfaces
{
    public interface IProductService : IDisposable
    {
        List<ProductViewModel> GetAll();

        PagedResult<ProductViewModel> GetAllPaging(int? categoryId, string keyword, int page, int pageSize);
    }
}