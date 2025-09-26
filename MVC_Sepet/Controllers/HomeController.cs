using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MVC_Sepet.CartModels;
using MVC_Sepet.Models;
using MVC_Sepet.Utils;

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

            //Ürünü sorgusuz sualsiz sessiona eklemeyeceğiz çünkü kullanıcı daha önceden oluşturmuş olabilir

            CartSession cartSession;//null
            if (SessionHelper.GetProductFromSession<CartSession>(HttpContext.Session,"sepet") == null)
            {
                cartSession = new CartSession();//İstemcinin RAM inde örnek alınır.
            }
            else
            {
                cartSession = SessionHelper.GetProductFromSession<CartSession>(HttpContext.Session, "sepet");
            }

            //cart içerisine ürün ekleme
            CartModel cartModel = new CartModel
            {
                Product = product
            };

            cartSession.AddItem(cartModel);

            SessionHelper.SetProductSession(HttpContext.Session, "sepet", cartSession);

            TempData["Success"] = $"{product.ProductName} sepete eklendi.";
            TempData["CartCount"] = SessionHelper.GetProductFromSession<CartSession>(HttpContext.Session, "sepet").MyCart.Count;//Sepetin adedini tutacak

            //CartSession cartSession = new CartSession();

            //CartModel cartModel = new CartModel();
            //cartModel.Product = product;

            //cartSession.AddItem(cartModel);

            return RedirectToAction("Index");
        }

        public IActionResult MyCart()
        {
            var sepet = SessionHelper.GetProductFromSession<CartSession>(HttpContext.Session, "sepet");

            if (sepet == null)
            {
                return RedirectToAction("Index");
            }
            return View(sepet);
        }

        public IActionResult CompleteCart()
        {
            var sepet = SessionHelper.GetProductFromSession<CartSession>(HttpContext.Session, "sepet");

            if (sepet == null)
            {
                return RedirectToAction("Index");
            }
            
            HttpContext.Session.Remove("sepet");
            TempData["Success"] = "Alışveriş tamamlandı! Sepetiniz boşaltıldı";

            return RedirectToAction("Index");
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
