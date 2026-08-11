namespace BackendFiorello.Models
{
    public class SliderImage : BaseEntity
    {
        public string ImageName { get; set; }
        public int SliderInfoId { get; set; }
        public SliderInfo SliderInfos { get; set; }
    }
}
