namespace BackendFiorello.Models
{
    public class OwlInfo : BaseEntity
    {
        public string Text { get; set; }
        public ICollection<OwlImage> OwlImages { get; set; }
    }
}
