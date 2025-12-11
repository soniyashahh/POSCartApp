using Microsoft.AspNetCore.Mvc;
using POSCartApp.Models;
using POSCartApp.Repositories;
using System.Threading.Tasks;

namespace POSCartApp.Controllers
{
    public class OrdersController : Controller
    {
        private readonly IOrderRepository _orders;

        public OrdersController(IOrderRepository orders) => _orders = orders;

        public async Task<IActionResult> Index()
        {
            var list = await _orders.GetAllAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var o = await _orders.GetByIdAsync(id);
            if (o == null) return NotFound();
            return View(o);
        }
    }
}
