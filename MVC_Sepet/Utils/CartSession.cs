using MVC_Sepet.CartModels;

namespace MVC_Sepet.Utils
{
    public class CartSession
    {
        //List<CartModel> MyCart = new List<CartModel>();//Dilediğimiz kadar instance alabilip ürün ekleyebiliriz.
        public Dictionary<int, CartModel> MyCart = new Dictionary<int, CartModel>();//İlki id tipi 

        public void AddItem(CartModel cartModel)
        {
            #region List işlemi
            //foreach (var item in MyCart)
            //{
            //    if (item.Product.ProductId == cartModel.Product.ProductId)
            //    {
            //        item.Quantity ++;
            //        return;//aynı id li ürünün birkaç kez eklenip sepette artış yapılmasından ziyade adet olarak artması için kullandığımız karar yapısı.
            //    }
            //    else
            //    {
            //        MyCart.Add(cartModel);
            //    }
            //} 
            #endregion
            if (MyCart.ContainsKey(cartModel.Product.ProductId))
            {
                MyCart[cartModel.Product.ProductId].Quantity += 1;
                return;
            }
            MyCart.Add(cartModel.Product.ProductId, cartModel);
        }
    }
}
