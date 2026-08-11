using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.Blogs;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _dbContext;
        public BlogService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<BlogUIVM>> GetAllUIAsync()
        {
            IEnumerable<BlogUIVM> blogs = await _dbContext.Blogs.Select(m => new BlogUIVM
            {
                Title = m.Title,
                Description = m.Description,
                Image = m.Image,
                Date = m.Date,
            }).ToListAsync();
            return blogs;
        }
    }
}
