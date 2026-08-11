using BackendFiorello.Models;
using BackendFiorello.ViewModels.BlogInfos;
using BackendFiorello.ViewModels.Blogs;
using BackendFiorello.ViewModels.Categories;
using BackendFiorello.ViewModels.ExpertInfos;
using BackendFiorello.ViewModels.Experts;
using BackendFiorello.ViewModels.OwlImages;
using BackendFiorello.ViewModels.OwlInfos;
using BackendFiorello.ViewModels.Products;
using BackendFiorello.ViewModels.SaySliders;
using BackendFiorello.ViewModels.SliderImages;
using BackendFiorello.ViewModels.SliderInfos;
using BackendFiorello.ViewModels.VideoInfos;
using BackendFiorello.ViewModels.Videos;

namespace BackendFiorello.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<SliderImageUIVM> SliderImages { get; set; }
        public SliderInfoUIVM SliderInfos  { get; set; }
        public IEnumerable<OwlImageUIVM> OwlImages { get; set; }
        public OwlInfoUIVM OwlInfos { get; set; }
        public IEnumerable<CategoryUIVM> Categories { get; set; }
        public IEnumerable<ProductUIVM> Products { get; set; }
        public VideoUIVM Video { get; set; }
        public VideoInfoUIVM VideoInfo { get; set; }
        public ExpertInfoUIVM ExpertInfos { get; set; }
        public IEnumerable<ExpertUIVM> Experts { get; set; }
        public BlogInfoUIVM BlogInfos { get; set; }
        public IEnumerable<BlogUIVM> Blogs { get; set; }
        public IEnumerable<SaySliderUIVM> SaySliders { get; set; }
    }
}
