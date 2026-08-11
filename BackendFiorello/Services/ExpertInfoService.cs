using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.ExpertInfos;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class ExpertInfoService : IExpertInfoService
    {
        private readonly AppDbContext _dbContext;
        public ExpertInfoService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<ExpertInfoUIVM> GetAllUIAsync()
        {
            ExpertInfoUIVM expertInfos = await _dbContext.ExpertInfos.OrderByDescending(m => m.Id).Select(m => new ExpertInfoUIVM
            {
                Title = m.Title,
                Description = m.Description,
            }).FirstOrDefaultAsync();
            return expertInfos;
        }
    }
}
