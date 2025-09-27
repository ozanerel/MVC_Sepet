using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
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

            if (product.UnitsInStock>0)
            {
                cartSession.AddItem(cartModel);
            }
            else
            {
                TempData["Error"] = "Ürün stoğu tükendi!";
                return RedirectToAction("Index");
            }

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

            //İlgili ürün bilgileri Order Detail içerisine aktarılacak
            Order order = new Order();
            order.CustomerId = "VINET";
            order.EmployeeId = 1;
            order.OrderDate = DateTime.Now;

            _context.Orders.Add(order);
            if (_context.SaveChanges()>0)//SaveChanges bize int değer verir -1 ise hata +1 ise başarılı bu yüzden karar yapısında bu şekilde uyguluyoruz
            {
                OrderDetail orderDetail = new OrderDetail();
                orderDetail.OrderId = order.OrderId;
                foreach (var product in sepet.MyCart.Values)
                {
                    orderDetail.ProductId = product.Product.ProductId;
                    orderDetail.UnitPrice = (decimal)product.Product.UnitPrice;//Product içerisinde nullable olduğu için hata veriyor bundan dolayı cast ettik
                    orderDetail.Quantity = (short)product.Quantity;

                    _context.OrderDetails.Add(orderDetail);
                    _context.SaveChanges();

                    Product p = _context.Products.Find(product.Product.ProductId);
                    p.UnitsInStock -= (short)product.Quantity;

                    _context.Update(p);
                    _context.SaveChanges();
                }
            }
            else
            {
                TempData["Error"] = "Sipariş oluşturulurken hata meydana geldi!";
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
