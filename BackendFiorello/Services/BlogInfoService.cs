using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.BlogInfos;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class BlogInfoService : IBlogInfoService
    {
        private readonly AppDbContext _dbContext;
        public BlogInfoService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<BlogInfoUIVM> GetAllUIAsync()
        {
            BlogInfoUIVM blogInfos = await _dbContext.BlogInfos.OrderByDescending(m => m.Id).Select(m => new BlogInfoUIVM
            {
                Description = m.Description,
                Title = m.Title,
            }).FirstOrDefaultAsync();
            return blogInfos;
        }
    }
}
