namespace Midonate.Models
{
    public class OrderDetails
    {
        public User User { get; set; }
        public Cart Cart { get; set; }
        public Order Order { get; set; }
    }
}
