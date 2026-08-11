using BackendFiorello.Data;
using BackendFiorello.Models;
using BackendFiorello.Services.Interfaces;
using BackendFiorello.ViewModels;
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
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendFiorello.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBlogInfoService _blogInfo;
        private readonly IBlogService _blog;
        private readonly ISaySliderService _saySlider;
        private readonly IExpertService _expert;
        private readonly IExpertInfoService _expertInfo;
        private readonly ICategoryService _category;
        private readonly IProductService _product;
        private readonly IVideoService _video;
        private readonly IVideoInfoService _videoInfo;
        private readonly ISliderImageService _sliderImage;
        private readonly ISliderInfoService _sliderInfo;
        private readonly IOwlImageService _owlImage;
        private readonly IOwlInfoService _owlInfo;

        public HomeController(IBlogInfoService blogInfo,
                             IBlogService blog,
                             ISaySliderService saySlider,
                             IExpertService expert,
                             IExpertInfoService expertInfo,
                             ICategoryService category,
                             IProductService product,
                             IVideoService video,
                             IVideoInfoService videoInfo,
                             ISliderImageService sliderImage,
                             ISliderInfoService sliderInfo,
                             IOwlImageService owlImage,
                             IOwlInfoService owlInfo)
        {
            _blog = blog;
            _blogInfo = blogInfo;
            _saySlider = saySlider;
            _expert = expert;
            _expertInfo = expertInfo;
            _category = category;
            _product = product;
            _video = video;
            _videoInfo = videoInfo;
            _sliderImage = sliderImage;
            _sliderInfo = sliderInfo;
            _owlImage = owlImage;
            _owlInfo = owlInfo;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<SliderImageUIVM> sliderImages = await _sliderImage.GetAllUIAsync();
            SliderInfoUIVM sliderInfos = await _sliderInfo.GetAllUIAsync();
            IEnumerable<OwlImageUIVM> owlImages = await _owlImage.GetAllUIAsync();
            OwlInfoUIVM owlInfos = await _owlInfo.GetAllUIAsync();
            IEnumerable<CategoryUIVM> categories = await _category.GetAllUIAsync();
            IEnumerable<ProductUIVM> products = await _product.GetAllUIAsync();
            VideoUIVM video = await _video.GetAllUIAsync();
            VideoInfoUIVM videoInfo = await _videoInfo.GetAllUIAsync();
            ExpertInfoUIVM expertInfos = await _expertInfo.GetAllUIAsync();
            IEnumerable<ExpertUIVM> experts = await _expert.GetAllUIAsync();
            BlogInfoUIVM blogInfos = await _blogInfo.GetAllUIAsync();
            IEnumerable<BlogUIVM> blogs = await _blog.GetAllUIAsync();
            IEnumerable<SaySliderUIVM> saySliders = await _saySlider.GetAllUIAsync();

            HomeVM model = new()
            {
                SliderImages = sliderImages,
                SliderInfos = sliderInfos,
                OwlImages = owlImages,
                OwlInfos = owlInfos,
                Categories = categories,
                Products = products,
                Video = video,
                VideoInfo = videoInfo,
                ExpertInfos = expertInfos,
                Experts = experts,
                Blogs = blogs,
                BlogInfos = blogInfos,
                SaySliders = saySliders,
            };
            return View(model);
        }
    }
}
