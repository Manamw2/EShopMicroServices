using JasperFx;

namespace Basket.API.Models
{
    public class ShoppingCart
    {
        [Identity]
        public string UserName { get; set; } = string.Empty;
        public List<ShoppingCartItem> ShoppingCartItems { get; set; } = new List<ShoppingCartItem>();
        public decimal TotalPrice => ShoppingCartItems.Sum(x => x.Price * x.Quantity);
        public ShoppingCart()
        {
            
        }
        public ShoppingCart(string userName)
        {
            UserName = userName;
        }
    }
}
