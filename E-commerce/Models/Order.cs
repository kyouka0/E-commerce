namespace E_commerce.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public int TotalAmount { get; set; }
        public Customer Customer { get; set; }
        public int CustimerId { get; set; }
        public List<Products> ? products { get; set; }
    }
}
