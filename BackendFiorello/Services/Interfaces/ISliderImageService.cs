using BackendFiorello.ViewModels.OwlImages;
using BackendFiorello.ViewModels.SliderImages;

namespace BackendFiorello.Services.Interfaces
{
    public interface ISliderImageService
    {
        Task<IEnumerable<SliderImageUIVM>> GetAllUIAsync();
    }
}
