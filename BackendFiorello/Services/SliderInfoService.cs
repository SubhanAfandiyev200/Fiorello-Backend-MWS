using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.SliderImages;
using BackendFiorello.ViewModels.SliderInfos;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class SliderInfoService : ISliderInfoService
    {
        private readonly AppDbContext _dbContext;
        public SliderInfoService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<SliderInfoUIVM> GetAllUIAsync()
        {
            SliderInfoUIVM sliderInfos = await _dbContext.SliderInfos.OrderByDescending(m => m.Id).Select(m => new SliderInfoUIVM
            {
                Description = m.Description,
                Title = m.Title,
                Logo = m.Logo,
            }).FirstOrDefaultAsync();
            return sliderInfos;
        }
    }
}
