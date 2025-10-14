namespace Lab08_JhostinYgauno.Models
{
    public class ClientOrderDto
    {
        public string ClientName { get; set; }
        public List<OrderDto> Orders { get; set; }
    }

    public class OrderDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
    }
}