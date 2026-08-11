using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.OwlImages;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class OwlImageService : IOwlImageService
    {
        private readonly AppDbContext _dbContext;
        public OwlImageService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<OwlImageUIVM>> GetAllUIAsync()
        {
            IEnumerable<OwlImageUIVM> owlImages = await _dbContext.OwlImages.Select(m => new OwlImageUIVM
            {
                ImageName = m.ImageName,
            }).ToListAsync();
            return owlImages;
        }
    }
}
