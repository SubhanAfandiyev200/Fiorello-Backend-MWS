using BackendFiorello.ViewModels.ExpertInfos;

namespace BackendFiorello.Services.Interfaces
{
    public interface IExpertInfoService
    {
        Task<ExpertInfoUIVM> GetAllUIAsync();
    }
}
