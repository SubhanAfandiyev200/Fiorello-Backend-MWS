using BackendFiorello.Models;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<SliderImage> SliderImages { get; set; }
        public DbSet<SliderInfo> SliderInfos { get; set; }
        public DbSet<OwlImage> OwlImages { get; set; }
        public DbSet<OwlInfo> OwlInfos { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Video> Video { get; set; }
        public DbSet<VideoInfo> VideoInfo { get; set; }
        public DbSet<ExpertInfo> ExpertInfos { get; set; }
        public DbSet<Expert> Experts { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogInfo> BlogInfos { get; set; }
        public DbSet<SaySlider> SaySliders { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
