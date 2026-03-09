using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practice.Models;
using Practice.Data;

namespace Practice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public OrdersController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> Get(
            [FromQuery] int? userId,
            [FromQuery] bool? isActive)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(o => o.UserId == userId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(o => o.IsActive == isActive.Value);
            }

            query = query.OrderByDescending(o => o.OrderDate);

            var orders = await query.ToListAsync();

            if (!orders.Any())
            {
                return NotFound();
            }

            return new ObjectResult(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return new ObjectResult(order);
        }

        [HttpPost("{userId}")]
        public async Task<ActionResult<Order>> Post(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Book)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
            {
                ModelState.AddModelError("Cart", "Cart is empty.");
                return BadRequest(ModelState);
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                IsActive = true,
                OrderItems = cart.Items.Select(item => new OrderItem
                {
                    BookId = item.BookId,
                    Quantity = item.Quantity,
                    Price = item.Book.Price
                }).ToList()
            };

            _context.Orders.Add(order);

            _context.CartItems.RemoveRange(cart.Items);
            cart.Items.Clear();

            await _context.SaveChangesAsync();

            return Ok(order);
        }


    }
}
