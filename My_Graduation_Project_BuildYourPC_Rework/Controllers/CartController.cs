using Microsoft.AspNetCore.Mvc;
using My_Graduation_Project_BuildYourPC_Rework.Data;
using My_Graduation_Project_BuildYourPC_Rework.Models;

namespace My_Graduation_Project_BuildYourPC_Rework.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDBContext _dbcontext; // dbcontext

        public CartController(AppDBContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();
            return View(cart);
        }
        public IActionResult AddToCart(int productId)
        {
            var product = _dbcontext.Products.Find(productId);

            if (product == null)
                return NotFound();

            var cart = HttpContext.Session.GetJson<Cart>("Cart") ?? new Cart();

            var cartItem = cart.Items.FirstOrDefault(item => item.ProductId == productId);

            if (cartItem != null)
            {
                cartItem.Quantity++;
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.ID,
                    ProductName = product.ProductName,
                    Price = product.ProductPrice,
                    Quantity = 1
                });
            }

            HttpContext.Session.SetJson("Cart", cart);

            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.GetJson<Cart>("Cart");

            if (cart != null)
            {
                var cartItem = cart.Items.FirstOrDefault(item => item.ProductId == productId);
                if (cartItem != null)
                {
                    cart.Items.Remove(cartItem);
                    HttpContext.Session.SetJson("Cart", cart);
                }
            }

            return RedirectToAction("Index");
        }

        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var cart = HttpContext.Session.GetJson<Cart>("Cart");

            if (cart != null)
            {
                var cartItem = cart.Items.FirstOrDefault(item => item.ProductId == productId);
                if (cartItem != null)
                {
                    cartItem.Quantity = quantity;
                    HttpContext.Session.SetJson("Cart", cart);
                }
            }

            return RedirectToAction("Index");
        }

        public IActionResult Checkout(decimal total)
        {
            decimal totalPrice = total;
            HttpContext.Session.SetString("TotalPrice", totalPrice.ToString());
            return RedirectToAction("Index", "Payment");
        }
    }
}
