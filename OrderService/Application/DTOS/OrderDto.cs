using OrderDomain.Mediators;

namespace OrderInfrastructure.DTOS
{
    public class OrderDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public double TotalAmount { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

}
