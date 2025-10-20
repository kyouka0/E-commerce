namespace E_commerce.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string Name { get;set; }
        public string Description { get; set; } = string.Empty;
        public List<Products> Products { get; set; }
    }
}
