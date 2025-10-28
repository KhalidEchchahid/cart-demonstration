using EcommerceCart.Models;
using System.Text.Json;

namespace EcommerceCart.Services
{
    public class CartService
    {
        private const string CartCookieName = "ShoppingCart";

        public List<CartItem> GetCartFromCookie(/* `IRequestCookieCollection` is an interface in C#
        that represents a collection of cookies sent with an
        HTTP request. In the context of the `CartService`
        class provided, `IRequestCookieCollection` is used
        as a parameter type for the `GetCartFromCookie`
        method to retrieve the shopping cart data stored in
        a cookie from the incoming request. The method
        attempts to deserialize the cart data from the
        cookie value and returns it as a list of `CartItem`
        objects. */
        IRequestCookieCollection cookies)
        {
            if (cookies.TryGetValue(CartCookieName, out var cartJson))
            {
                try
                {
                    return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
                }
                catch
                {
                    return new List<CartItem>();
                }
            }
            return new List<CartItem>();
        }

        public void SaveCartToCookie(IResponseCookies cookies, List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            var cookieOptions = new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(30),
                HttpOnly = false,
                IsEssential = true
            };
            cookies.Append(CartCookieName, cartJson, cookieOptions);
        }

        public void AddToCart(List<CartItem> cart, Product product, int quantity = 1)
        {
            var existingItem = cart.FirstOrDefault(c => c.ProductId == product.Id);
            
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity
                });
            }
        }

        public void RemoveFromCart(List<CartItem> cart, int productId)
        {
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
            }
        }

        public void UpdateQuantity(List<CartItem> cart, int productId, int quantity)
        {
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }
        }

        public decimal GetCartTotal(List<CartItem> cart)
        {
            return cart.Sum(item => item.Total);
        }

        public void ClearCart(IResponseCookies cookies)
        {
            cookies.Delete(CartCookieName);
        }
    }
}
