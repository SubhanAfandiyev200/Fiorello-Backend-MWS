using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.Experts;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class ExpertService : IExpertService
    {
        private readonly AppDbContext _dbContext;
        public ExpertService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<ExpertUIVM>> GetAllUIAsync()
        {
            IEnumerable<ExpertUIVM> experts = await _dbContext.Experts.Select(m => new ExpertUIVM
            {
                FullName = m.FullName,
                Image = m.Image,
                Role = m.Role,
            }).ToListAsync();
            return experts;
        }
    }
}
