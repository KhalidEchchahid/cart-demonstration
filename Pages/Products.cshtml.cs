using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceCart.Models;
using EcommerceCart.Services;

namespace EcommerceCart.Pages
{
    public class ProductsModel : PageModel
    {
        private readonly ProductService _productService;
        private readonly CartService _cartService;

        public ProductsModel(ProductService productService, CartService cartService)
        {
            _productService = productService;
            _cartService = cartService;
        }

        public List<Product> Products { get; set; } = new();
        public int CartItemCount { get; set; }

        public void OnGet()
        {
            Products = _productService.GetAllProducts();
            var cart = _cartService.GetCartFromCookie(Request.Cookies);
            CartItemCount = cart.Sum(c => c.Quantity);
        }

        public IActionResult OnPostAddToCart(int productId, int quantity = 1)
        {
            var product = _productService.GetProductById(productId);
            if (product == null)
            {
                return NotFound();
            }

            var cart = _cartService.GetCartFromCookie(/* In the provided C# code snippet, `Request` is
            an object that represents the incoming HTTP
            request in an ASP.NET Core Razor Pages
            application. It is used to access information
            about the current request, such as cookies,
            query parameters, headers, and other
            request-related data. */
            Request.Cookies);
            _cartService.AddToCart(cart, product, quantity);
            _cartService.SaveCartToCookie(Response.Cookies, cart);

            TempData["Message"] = $"{product.Name} added to cart!";
            return RedirectToPage();
        }
    }
}
