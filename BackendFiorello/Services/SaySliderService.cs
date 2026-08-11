using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.SaySliders;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class SaySliderService : ISaySliderService
    {
        private readonly AppDbContext _dbContext;
        public SaySliderService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<SaySliderUIVM>> GetAllUIAsync()
        {
            IEnumerable<SaySliderUIVM> saySliders = await _dbContext.SaySliders.Select(m => new SaySliderUIVM
            {
                Image = m.Image,
                Description = m.Description,
                FullName = m.FullName,
                Role = m.Role
            }).ToListAsync();
            return saySliders;
        }
    }
}
