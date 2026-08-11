namespace BackendFiorello.Models
{
    public class Expert : BaseEntity
    {
        public string Image { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public int ExpertInfoId { get; set; }
        public ExpertInfo ExpertInfos { get; set; }
    }
}
