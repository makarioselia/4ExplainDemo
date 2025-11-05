using OrderDomain;

namespace Domain
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; }   // ID from IdentityServer
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public double TotalAmount { get; set; }

        public ICollection<OrderItem> Items { get; set; }
    }


}
