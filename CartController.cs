using Microsoft.AspNetCore.Mvc;
using POSCartApp.Models;
using POSCartApp.Repositories;
using System.Threading.Tasks;

namespace POSCartApp.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductRepository _products;
        private readonly ISuspendedCartRepository _suspended;
        private readonly IOrderRepository _orders;
        private readonly IHttpContextAccessor _http;

        public CartController(IProductRepository products, ISuspendedCartRepository suspended, IOrderRepository orders, IHttpContextAccessor http)
        {
            _products = products;
            _suspended = suspended;
            _orders = orders;
            _http = http;
        }

        //========================= CART HOME ============================
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        //========================= ADD PRODUCT ==========================
        public async Task<IActionResult> Add(int id)
        {
            var product = await _products.GetByIdAsync(id);
            if (product == null) return NotFound();

            var cart = GetCart();

            var existing = cart.Items.FirstOrDefault(x => x.ProductId == id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = id,
                    ProductName = product.Name,
                    UnitPrice = product.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        //========================= UPDATE QUANTITY ==========================
        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int qty)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(x => x.ProductId == productId);

            if (item != null)
            {
                item.Quantity = qty <= 0 ? 1 : qty;
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        //========================= REMOVE ITEM ==========================
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
                cart.Items.Remove(item);

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        //========================= APPLY DISCOUNT ==========================
        [HttpPost]
        public IActionResult ApplyDiscount(decimal discount)
        {
            var cart = GetCart();
            cart.DiscountAmount = discount;

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        //========================= PAYMENT PAGE ==========================
        public IActionResult Payment()
        {
            var cart = GetCart();
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Payment(string paymentMode)
        {
            var cart = GetCart();

            // Build order
            var order = new Order
            {
                OrderNumber = "ORD" + DateTime.UtcNow.Ticks,
                CreatedAt = DateTime.UtcNow,
                TotalItems = cart.TotalItems,
                Subtotal = cart.Subtotal,
                DiscountAmount = cart.DiscountAmount,
                TaxAmount = cart.TaxAmount,
                TotalPayable = cart.TotalPayable,
                Items = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    Subtotal = i.Subtotal
                }).ToList()
            };

            // Save order via repository
            // attach payment mode
            order.PaymentMode = paymentMode;

            // Save order via repository
            await _orders.AddAsync(order);

            // Clear cart
            SaveCart(new CartViewModel());

            // Redirect to order details (bill)
            return RedirectToAction("Details", "Orders", new { id = order.Id });
        }

        //========================= CREATE BILL (NO PAYMENT) ==================
        public async Task<IActionResult> Bill()
        {
            var cart = GetCart();
            if (cart == null || !cart.Items.Any())
                return RedirectToAction("Index");

            var order = new Order
            {
                OrderNumber = "BILL" + DateTime.UtcNow.Ticks,
                CreatedAt = DateTime.UtcNow,
                TotalItems = cart.TotalItems,
                Subtotal = cart.Subtotal,
                DiscountAmount = cart.DiscountAmount,
                TaxAmount = cart.TaxAmount,
                TotalPayable = cart.TotalPayable,
                Items = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    UnitPrice = i.UnitPrice,
                    Quantity = i.Quantity,
                    Subtotal = i.Subtotal
                }).ToList()
            };

            await _orders.AddAsync(order);

            // clear cart after billing
            SaveCart(new CartViewModel());

            return RedirectToAction("Details", "Orders", new { id = order.Id });
        }

        //========================= CLEAR CART ==========================
        public IActionResult Cancel()
        {
            SaveCart(new CartViewModel());
            return RedirectToAction("Index");
        }

        //========================= SUSPEND CART ==========================
        public async Task<IActionResult> Suspend()
        {
            var cart = GetCart();

            // Save suspended cart in repository keyed by session id
            var sessionId = _http.HttpContext.Session.Id ?? "default";
            await _suspended.SaveSuspendedAsync(sessionId, cart);

            // Clear main cart
            SaveCart(new CartViewModel());

            // mark session as having a suspended cart (so UI can show resume)
            _http.HttpContext.Session.SetString("HAS_SUSPENDED", "1");

            return RedirectToAction("Index");
        }

        //========================= RESUME SUSPENDED CART ==================
        public async Task<IActionResult> Resume()
        {
            var sessionId = _http.HttpContext.Session.Id ?? "default";
            var suspended = await _suspended.GetSuspendedAsync(sessionId);

            if (suspended != null)
            {
                SaveCart(suspended);
                await _suspended.RemoveSuspendedAsync(sessionId);
                // remove suspended flag
                _http.HttpContext.Session.Remove("HAS_SUSPENDED");
            }

            return RedirectToAction("Index");
        }

        //========================= SESSION HANDLING ==========================
        private CartViewModel GetCart()
        {
            return _http.HttpContext.Session.Get<CartViewModel>("CART") ?? new CartViewModel();
        }

        private void SaveCart(CartViewModel cart)
        {
            _http.HttpContext.Session.Set("CART", cart);
        }
    }
}
