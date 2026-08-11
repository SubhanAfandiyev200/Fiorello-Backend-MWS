using BackendFiorello.ViewModels.SaySliders;

namespace BackendFiorello.Services.Interfaces
{
    public interface ISaySliderService
    {
        Task<IEnumerable<SaySliderUIVM>> GetAllUIAsync();
    }
}
