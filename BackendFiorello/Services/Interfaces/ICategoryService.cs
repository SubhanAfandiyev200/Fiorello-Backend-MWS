using BackendFiorello.ViewModels.Categories;

namespace BackendFiorello.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryUIVM>> GetAllUIAsync();
    }
}
