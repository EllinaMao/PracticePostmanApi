
namespace Practice.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public bool IsActive { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
    }
}
