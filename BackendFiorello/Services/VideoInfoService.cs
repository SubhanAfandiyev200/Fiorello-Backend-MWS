using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.VideoInfos;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class VideoInfoService : IVideoInfoService
    {
        private readonly AppDbContext _dbContext;
        public VideoInfoService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<VideoInfoUIVM> GetAllUIAsync()
        {
            VideoInfoUIVM videoInfo = await _dbContext.VideoInfo.OrderByDescending(m => m.Id).Select(m => new VideoInfoUIVM
            {
                Description = m.Description,
                List1 = m.List1,
                List2 = m.List2,
                List3 = m.List3,
                Logo = m.Logo,
                Title = m.Title,
            }).FirstOrDefaultAsync();
            return videoInfo;
        }
    }
}
