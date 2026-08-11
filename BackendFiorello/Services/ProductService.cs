using BackendFiorello.Data;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels.Products;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _dbContext;
        public ProductService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<ProductUIVM>> GetAllUIAsync()
        {
            IEnumerable<ProductUIVM> products = await _dbContext.Products.Select(m => new ProductUIVM
            {
                Name = m.Name,
                ImageName = m.ImageName,
                CategoryId = m.CategoryId,
                Price = m.Price,
            }).ToListAsync();
            return products;
        }
    }
}
