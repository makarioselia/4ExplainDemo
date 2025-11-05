namespace GateWay.DTOs
{
    public class OrderWithProductsDto
    {
        public int OrderId { get; set; }
        public string UserId { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

}
