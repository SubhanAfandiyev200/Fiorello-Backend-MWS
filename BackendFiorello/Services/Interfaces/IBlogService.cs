using BackendFiorello.ViewModels.Blogs;

namespace BackendFiorello.Services.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<BlogUIVM>> GetAllUIAsync();
    }
}
