using BackendFiorello.ViewModels.Products;
using BackendFiorello.ViewModels.VideoInfos;

namespace BackendFiorello.Services.Interfaces
{
    public interface IVideoInfoService
    {
        Task<VideoInfoUIVM> GetAllUIAsync();
    }
}
