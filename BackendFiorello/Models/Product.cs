namespace BackendFiorello.Models
{
    public class Product : BaseEntity
    {
        public string ImageName { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Category Categories { get; set; }
        public int CategoryId { get; set; }
        //public bool MainImage { get; set; }
    }
}
