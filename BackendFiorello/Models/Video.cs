namespace BackendFiorello.Models
{
    public class Video : BaseEntity
    {
        public VideoInfo VideoInfo { get; set; }
        public int VideoInfoId { get; set; }
        public string Name { get; set; }
    }
}
