using BackendFiorello.ViewModels.OwlImages;
using BackendFiorello.ViewModels.OwlInfos;

namespace BackendFiorello.Services.Interfaces
{
    public interface IOwlInfoService
    {
        Task<OwlInfoUIVM> GetAllUIAsync();
    }
}
