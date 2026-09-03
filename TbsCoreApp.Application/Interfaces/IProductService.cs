using TbsCoreApp.Application.ViewModels.Product;

namespace TbsCoreApp.Application.Interfaces
{
    public interface IProductService : IDisposable
    {
        List<ProductViewModel> GetAll();
    }
}