using BackendFiorello.ViewModels.Experts;

namespace BackendFiorello.Services.Interfaces
{
    public interface IExpertService
    {
        Task<IEnumerable<ExpertUIVM>> GetAllUIAsync();
    }
}
