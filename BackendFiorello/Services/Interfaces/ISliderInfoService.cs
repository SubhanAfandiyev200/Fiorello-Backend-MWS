using BackendFiorello.ViewModels.OwlImages;
using BackendFiorello.ViewModels.SliderInfos;

namespace BackendFiorello.Services.Interfaces
{
    public interface ISliderInfoService
    {
        Task<SliderInfoUIVM> GetAllUIAsync();
    }
}
