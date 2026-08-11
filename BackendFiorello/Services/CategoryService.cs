using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.Categories;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _dbContext;
        public CategoryService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<CategoryUIVM>> GetAllUIAsync()
        {
            IEnumerable<CategoryUIVM> categories = await _dbContext.Categories.Select(m => new CategoryUIVM
            {
                Id = m.Id,
                Name = m.Name,
            }).ToListAsync();
            return categories;
        }
    }
}
