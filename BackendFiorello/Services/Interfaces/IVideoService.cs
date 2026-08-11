using BackendFiorello.ViewModels.Products;
using BackendFiorello.ViewModels.Videos;

namespace BackendFiorello.Services.Interfaces
{
    public interface IVideoService
    {
        Task<VideoUIVM> GetAllUIAsync();
    }
}
