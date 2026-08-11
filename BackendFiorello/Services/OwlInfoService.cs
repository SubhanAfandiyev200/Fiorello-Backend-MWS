using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.OwlInfos;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class OwlInfoService : IOwlInfoService
    {
        private readonly AppDbContext _dbContext;
        public OwlInfoService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<OwlInfoUIVM> GetAllUIAsync()
        {
            OwlInfoUIVM owlInfos = await _dbContext.OwlInfos.OrderByDescending(m => m.Id).Select(m => new OwlInfoUIVM
            {
                Text = m.Text,
            }).FirstOrDefaultAsync();
            return owlInfos;
        }
    }
}
