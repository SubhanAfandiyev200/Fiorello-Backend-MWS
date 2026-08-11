using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.Videos;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class VideoService : IVideoService
    {
        private readonly AppDbContext _dbContext;
        public VideoService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<VideoUIVM> GetAllUIAsync()
        {
            VideoUIVM video = await _dbContext.Video.OrderByDescending(m => m.Id).Select(m => new VideoUIVM
            {
                Name = m.Name,
            }).FirstOrDefaultAsync();
            return video;
        }
    }
}
