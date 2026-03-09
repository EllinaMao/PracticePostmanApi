using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Practice.Models;
using Practice.Data;

namespace Practice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ApplicationContext _context;

        public CartController(ApplicationContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<Cart>> Get(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Book)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return NotFound();
            }

            return new ObjectResult(cart);
        }

        [HttpPost("{userId}/items")]
        public async Task<ActionResult<CarItem>> Post(int userId, [FromBody] AddToCart request)
        {
            if (request == null)
            {
                ModelState.AddModelError("Request", "Request cannot be null.");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _context.Users
                .Include(u => u.Cart)
                .ThenInclude(c => c.Items)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                return NotFound();
            }

            if (user.Cart == null)
            {
                user.Cart = new Cart { UserId = userId, Items = new List<CarItem>() };
                _context.Carts.Add(user.Cart);
                await _context.SaveChangesAsync();
            }

            var book = await _context.Books.FindAsync(request.BookId);
            if (book == null)
            {
                return NotFound();
            }

            var existingItem = user.Cart.Items.FirstOrDefault(i => i.BookId == request.BookId);

            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
                _context.CartItems.Update(existingItem);
            }
            else
            {
                var cartItem = new CarItem
                {
                    CartId = user.Cart.Id,
                    BookId = request.BookId,
                    Quantity = request.Quantity
                };
                user.Cart.Items.Add(cartItem);
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();

            return Ok(user.Cart.Items);
        }

        [HttpDelete("{userId}/items/{itemId}")]
        public async Task<ActionResult> Delete(int userId, int itemId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                return NotFound();
            }

            var item = cart.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
            {
                return NotFound();
            }

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(item);
        }
    }


}
