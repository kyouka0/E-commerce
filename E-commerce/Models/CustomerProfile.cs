namespace E_commerce.Models
{
    public class CustomerProfile
    {
        public int CustomerProfileId { get; set; }
        public string Address { get; set; } = string.Empty;
        public int Age { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

    }
}
