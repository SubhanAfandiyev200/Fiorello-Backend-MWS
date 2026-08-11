using BackendFiorello.ViewModels.Products;

namespace BackendFiorello.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductUIVM>> GetAllUIAsync();
    }
}
