namespace BackendFiorello.Models
{
    public class SliderInfo : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Logo { get; set; }
        public ICollection<SliderImage> SliderImages { get; set; }
    }
}
