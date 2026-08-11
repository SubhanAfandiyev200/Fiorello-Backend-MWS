namespace BackendFiorello.Models
{
    public class OwlImage : BaseEntity
    {
        public string ImageName { get; set; }
        public OwlInfo OwlInfos { get; set; }
        public int OwlInfoId { get; set; }
    }
}
