namespace BackendFiorello.Models
{
    public class VideoInfo : BaseEntity
    {
        public Video Video { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string List1 { get; set; }
        public string List2 { get; set; }
        public string List3 { get; set; }
        public string Logo { get; set; }

    }
}
