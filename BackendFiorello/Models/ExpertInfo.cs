namespace BackendFiorello.Models
{
    public class ExpertInfo : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public ICollection<Expert> Experts { get; set; }
    }
}
