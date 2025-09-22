using MVC_Sepet.Models;

namespace MVC_Sepet.CartModels
{
    public class CartModel//Sepet Nesnesi
    {
        public CartModel()
        {
            //CartModel ayağa kaldırıldığında quantity bir 
            Quantity = 1;
        }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal? SubTotal
        {
            get
            {
                return Product.UnitPrice * Quantity;
            }
        }
    }
}
