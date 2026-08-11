using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.SliderImages;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class SliderImageService : ISliderImageService
    {
        private readonly AppDbContext _dbContext;
        public SliderImageService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<SliderImageUIVM>> GetAllUIAsync()
        {
            IEnumerable<SliderImageUIVM> sliderImages = await _dbContext.SliderImages.Select(m => new SliderImageUIVM
            {
                ImageName = m.ImageName,
            }).ToListAsync();
            return sliderImages;
        }
    }
}
