using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace MVC_Sepet.Utils
{
    public class SessionHelper
    {
        /*
         -MyCart isminde bir adet koleksiyon bulunmaktadır. bu koleksiyon sepeti temsil eden bir nesne olarak Server'da session olarak tutulması gerekmektedir. Bu nedenle proje içerisinde tanımlnan SessionHelper isimli nesne, Mycart isimli sepetimizi Json'a dönüştürerek server'da sesion içerisinde saklanmasına olanak sağlar. Daha sonra istediğimizde bu saklnan session istemiş olduğumuz Tip'e dönüştürülerek tekrar bize teslim edilir.
         */

        //Session oluşturacak, json a dönüştürecek yapı

        //Set Session Item= Bu method server a gidecek verilmiş olan isim özelinde(örnek:cartSession) var mı ona bakacak yoksa oluşturacak.Oluşturmuş olduğumuz MyCart burada tutulacak
        public static void SetProductSession(ISession session,string key,object value)
        {
            var jsonFormat = JsonConvert.SerializeObject(value);//Value nesnesini json formatına dönüştürdük string olarak tutuyor jsonFormat içerisinde
            session.SetString(key, jsonFormat);
        }

        //Get Session Item=Server a gidecek cartSession varsa bize teslim edecek

        public static T GetProductFromSession<T>(ISession session,string key)
        {
            var result = session.GetString(key);

            if (result == null)
            {
                return default(T);//Generic tipte T için ne iletildiyse o tip olduğu gibi geri döner(null)
            }
            else
            {
                var deserialize = JsonConvert.DeserializeObject<T>(result);
                return deserialize;
            }
        }

    }
}
