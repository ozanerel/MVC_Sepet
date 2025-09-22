using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_Sepet.CartModels;
using MVC_Sepet.Models;

namespace MVC_Sepet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly NorthwndContext _context;

        public HomeController(ILogger<HomeController> logger,NorthwndContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.OrderByDescending(p => p.ProductId).ToList();
            return View(products);
        }

        public IActionResult AddToCart(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index");
            }

            CartModel model = new CartModel();
            model.Product = product;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
