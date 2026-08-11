using BackendFiorello.ViewModels.BlogInfos;

namespace BackendFiorello.Services.Interfaces
{
    public interface IBlogInfoService
    {
        Task<BlogInfoUIVM> GetAllUIAsync();
    }
}
