using BackendFiorello.ViewModels.OwlImages;

namespace BackendFiorello.Services.Interfaces
{
    public interface IOwlImageService
    {
        Task<IEnumerable<OwlImageUIVM>> GetAllUIAsync();
    }
}
