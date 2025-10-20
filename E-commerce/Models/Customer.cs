namespace E_commerce.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get;set; }
        public string Phone { get; set; }
        public string Password { get; set; }
         public string ConfirmePassword { get; set; }
        public  CustomerProfile CustomerProfile { get; set; }
        public  List<Order> orders { get; set; }
    }
}
