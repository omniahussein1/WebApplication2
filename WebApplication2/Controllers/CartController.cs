using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;


namespace WebApplication2.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            var userId = _userManager.GetUserId(User);

            var cart = _context.Carts
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
                return View(new List<CartItem>());

            var items = _context.CartItems
                      .Where(c => c.CartId == cart.Id)
                       .Include(c => c.Product)
                        .ToList();

            ViewBag.Total = items.Sum(x => x.Product.Price * x.Quantity);

            
            return View(items);
        }
        public IActionResult AddToCart(int productId)

        {
            var userId = _userManager.GetUserId(User);

            var product = _context.Products.Find(productId);

            if (product == null)
                return NotFound();


            var cart = _context.Carts
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId
                };

                _context.Carts.Add(cart);
                _context.SaveChanges();
            }
            var cartItem = _context.CartItems
                .FirstOrDefault(ci => ci.CartId == cart.Id && ci.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity++;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = 1
                };

                _context.CartItems.Add(cartItem);
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult Remove(int id)
        {
            var item = _context.CartItems.Find(id);

            if (item == null)
                return NotFound();

            _context.CartItems.Remove(item);
            _context.SaveChanges();

            return RedirectToAction("Index" );
        }
        public IActionResult Increase(int id)
        {
            var item = _context.CartItems.Find(id);

            if (item == null)
                return NotFound();

            item.Quantity++;

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult Decrease(int id)
        {
            var item = _context.CartItems.Find(id);

            if (item == null)
                return NotFound();

            item.Quantity--;

            if (item.Quantity <= 0)
            {
                _context.CartItems.Remove(item);
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        
       public IActionResult Checkout()
        {
            var userId = _userManager.GetUserId(User);

            var cart = _context.Carts
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
                return NotFound();

            var items = _context.CartItems
                .Where(c => c.CartId == cart.Id)
                .Include(c => c.Product)
                .ToList();

            if (!items.Any())
                return RedirectToAction("Index");

            var order = new Order
            {

                OrderDate = DateTime.Now,
                TotalAmount = items.Sum(x => x.Product.Price * x.Quantity),
                UserId = userId,
                AddressId = 1    // مؤقت
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            var orderItems = new List<OrderItem>();

            foreach (var item in items)
            {
                orderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price
                });
            }

            _context.OrderItems.AddRange(orderItems);

            _context.CartItems.RemoveRange(items);

            _context.SaveChanges();

            return RedirectToAction("Success", "Order", new { id = order.Id });
        }
    }
}
