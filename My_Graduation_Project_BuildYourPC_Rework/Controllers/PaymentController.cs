using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_Graduation_Project_BuildYourPC_Rework.Data;
using My_Graduation_Project_BuildYourPC_Rework.Models;
using My_Graduation_Project_BuildYourPC_Rework.ViewModels;

namespace My_Graduation_Project_BuildYourPC_Rework.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly AppDBContext _appDBContext;
        private const string CartSessionkey = "Cart";
        public PaymentController(UserManager<Users> userManager, AppDBContext appDBContext)
        {
            _userManager = userManager;
            _appDBContext = appDBContext;
        }
        public IActionResult Index()
        {
            string totalPriceString = HttpContext.Session.GetString("TotalPrice");
            decimal totalPrice = 0;

            if (!string.IsNullOrEmpty(totalPriceString))
            {
                totalPrice = Convert.ToDecimal(totalPriceString);
            }
            ViewBag.TotalPrice = totalPrice;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(decimal total, OrderDetailsViewModel orderdto)
        {
            var cart = HttpContext.Session.GetJson<Cart>(CartSessionkey);

            if(cart == null || !cart.Items.Any())
            {
                TempData["ErrorMessage"] = "Cart is empty";
                return RedirectToAction("Index", "Cart");
            }

            using var transaction = await _appDBContext.Database.BeginTransactionAsync();

            foreach(var cartItem in cart.Items)
            {
                var product = await _appDBContext.Products.FindAsync(cartItem.ProductId);
                if(product == null)
                {
                    TempData["ErrorMessage"] = "Prouduct is empty";
                    return RedirectToAction("Index", "Cart");
                }
                if(product.StockQuantity < cartItem.Quantity)
                {
                    TempData["ErrorMessage"] = "Prouduct is not available";
                    return RedirectToAction("Index", "Cart");
                }

                product.StockQuantity -= cartItem.Quantity;
                _appDBContext.Products.Update(product);
            }
            

            var userid = _userManager.GetUserId(User);
            OrderDetails payment = new OrderDetails
            {
                UserId = userid,
                Amount = Convert.ToInt32(total),
                OrderNumber = GenerateOrderNumber(),
                PhoneNumber = orderdto.PhoneNumber,
                ShipDistrict = orderdto.ShipDistrict,
                ShipCommitee = orderdto.ShipCommitee,
                ShipAddress = orderdto.ShipAddress,
                Process = "Pending",
                PaymentDate = DateTime.Now,
            };
            _appDBContext.OrderDetails.Add(payment);
            await _appDBContext.SaveChangesAsync();
            await transaction.CommitAsync();

            HttpContext.Session.Remove(CartSessionkey);

            return View("Success", payment);
        }
        public IActionResult Success()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            var userid = _userManager.GetUserId(User);
            var orders = await _appDBContext.OrderDetails.Where(o => o.UserId == userid).OrderByDescending(o => o.PaymentDate).ToListAsync();
            return View(orders);
        }
        public string GenerateOrderNumber()
        {
            Random random = new Random();
            return DateTime.Now.ToString("yyyyMMdd") + random.Next(1000, 9999).ToString();
        }
    }
}
