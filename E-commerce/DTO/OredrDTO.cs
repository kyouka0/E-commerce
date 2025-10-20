using E_commerce.Models;

namespace E_commerce.DTO
{
    public class OredrDTO
    {
        public DateTime OrderDate { get; set; }
        public int TotalAmount { get; set; }
        public int CustimerId { get; set; }
    }
}
