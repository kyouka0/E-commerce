namespace E_commerce.Models
{
    public class Products
    {
        public int ProductsId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category  Category { get; set; }
        public List<Order> orders { get; set; }

    }
}
    