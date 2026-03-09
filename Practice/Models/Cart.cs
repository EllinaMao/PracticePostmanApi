
namespace Practice.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public List<CarItem> Items { get; set; } = new List<CarItem>();
    }
}
