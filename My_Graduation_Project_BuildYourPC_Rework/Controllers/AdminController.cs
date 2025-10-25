using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using My_Graduation_Project_BuildYourPC_Rework.Data;
using My_Graduation_Project_BuildYourPC_Rework.Models;
using My_Graduation_Project_BuildYourPC_Rework.ViewModels;

namespace My_Graduation_Project_BuildYourPC_Rework.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly AppDBContext _dbContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public AdminController(AppDBContext dbContext, IWebHostEnvironment webHostEnvironment)
        {
            _dbContext = dbContext;
            _webHostEnvironment = webHostEnvironment;
        }

        //Buh buteegdehuuniig admin page deer hevleh function
        public IActionResult Index()
        {
            var products = _dbContext.Products.OrderBy(p => p.StockQuantity).ToList();
            return View(products);
        }
        
        //Buh hereglegchiig hevleh heseg
        public IActionResult AllUsers()
        {
            var users = _dbContext.Users.ToList();
            return View(users);
        }
        public IActionResult AllOrders()
        {
            var orders = _dbContext.OrderDetails.OrderByDescending(o=>o.PaymentDate).ToList();
            return View(orders);
        }

        //Process update functions
        public IActionResult ProcessCancel(int id)
        {
            var order = _dbContext.OrderDetails.Find(id);
            order.Process = "Canceled";
            _dbContext.OrderDetails.Update(order);
            _dbContext.SaveChanges();
            var orders = _dbContext.OrderDetails.OrderByDescending(o => o.PaymentDate).ToList();
            return View("AllOrders", orders);
        }
        public IActionResult ProcessShipping(int id)
        {
            var order = _dbContext.OrderDetails.Find(id);
            order.Process = "Shipping";
            _dbContext.OrderDetails.Update(order);
            _dbContext.SaveChanges();
            var orders = _dbContext.OrderDetails.OrderByDescending(o => o.PaymentDate).ToList();
            return View("AllOrders", orders);
        }
        public IActionResult ProcessCompleted(int id)
        {
            var order = _dbContext.OrderDetails.Find(id);
            order.Process = "Completed";
            _dbContext.OrderDetails.Update(order);
            _dbContext.SaveChanges();
            var orders = _dbContext.OrderDetails.OrderByDescending(o => o.PaymentDate).ToList();
            return View("AllOrders", orders);
        }

        //Hereglegchiin id-aar haih heseg
        public IActionResult SearchUser(string searchstring)
        {
            var products = _dbContext.Users.Where(u => u.Id.Contains(searchstring)).ToList();
            return View("AllUsers", products);
        }
        public IActionResult SearchOrder(string searchstring)
        {
            var orders = _dbContext.OrderDetails.Where(o => o.UserId.Contains(searchstring)).ToList();
            return View("AllOrders", orders);
        }
		public IActionResult SearchProduct(string searchstring)
		{
			var products = _dbContext.Products.Where(p => p.ProductName.Contains(searchstring) || p.ProductType.Contains(searchstring) || p.ProductBrand.Contains(searchstring)).ToList();
			return View("Index", products);
		}

		//Buteegdehuun nemeh function
		public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if(model.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "The image file is required.");
            }
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            string newfilename = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            newfilename += Path.GetExtension(model.ImageFile!.FileName);

            string imagefullpath = _webHostEnvironment.WebRootPath + "/products/" + newfilename;
            using (var stream = System.IO.File.Create(imagefullpath))
            {
                model.ImageFile.CopyTo(stream);
            }

            Products product = new Products()
            {
                ProductName = model.ProductName,
                ProductDescription = model.ProductDescription,
                ProductType = model.ProductType,
                ProductBrand = model.ProductBrand,
                ProductPrice = model.ProductPrice,
                StockQuantity = model.StockQuantity,
                ImageFileName = newfilename,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now,
            };

            _dbContext.Products.Add(product);
            await _dbContext.SaveChangesAsync();

            return RedirectToAction("Index", "Admin");
        }

        //Buteegdehuuniig zasvarlah function
        public IActionResult Edit(int id)
        {
            var product = _dbContext.Products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index", "Admin");
            }

            var productviewmodel = new ProductViewModel()
            {
                ProductName = product.ProductName,
                ProductDescription = product.ProductDescription,
                ProductType = product.ProductType,
                ProductBrand = product.ProductBrand,
                ProductPrice = product.ProductPrice,
                StockQuantity = product.StockQuantity,
            };

            ViewData["ProductID"] = product.ID;
            ViewData["ImageFileName"] = product.ImageFileName;
            ViewData["CreatedDate"] = product.CreatedDate.ToString("MM/dd/yyyy");

            return View(productviewmodel);
        }
        [HttpPost]
        public IActionResult Edit(int id, ProductViewModel model)
        {
            var product = _dbContext.Products.Find(id);

            if (product == null)
            {
                return RedirectToAction("Index", "Admin");
            }

            if (!ModelState.IsValid)
            {
                ViewData["ProductID"] = product.ID;
                ViewData["ImageFileName"] = product.ImageFileName;
                ViewData["CreatedDate"] = product.CreatedDate.ToString("MM/dd/yyyy");

                return View(model);
            }
            string newfilename = product.ImageFileName;
            if(model.ImageFile != null)
            {
                newfilename = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                newfilename += Path.GetExtension(model.ImageFile.FileName);

                string imagefullpath = _webHostEnvironment.WebRootPath + "/products/" + newfilename;
                using(var stream = System.IO.File.Create(imagefullpath))
                {
                    model.ImageFile.CopyTo(stream);
                }

                string oldimagefullpath = _webHostEnvironment.WebRootPath + "/products/" + product.ImageFileName;
                System.IO.File.Delete(oldimagefullpath);
            }

            product.ProductName = model.ProductName;
            product.ProductDescription = model.ProductDescription;
            product.ProductType = model.ProductType;
            product.ProductBrand = model.ProductBrand;
            product.ProductPrice = model.ProductPrice;
            product.StockQuantity = model.StockQuantity;
            product.ImageFileName = newfilename;
            product.ModifiedDate = DateTime.Now;

            
            _dbContext.SaveChanges();

            return RedirectToAction("Index", "Admin");
        }

        //Buteegdehuuniig hasah function
        public IActionResult Delete(int id)
        {
            var product = _dbContext.Products.Find(id);
            if (product == null)
            {
                return RedirectToAction("Index", "Admin");
            }

            string imagefullpath = _webHostEnvironment.WebRootPath + "/products/" + product.ImageFileName;
            System.IO.File.Delete(imagefullpath);

            _dbContext.Products.Remove(product);
            _dbContext.SaveChanges(true);

            return RedirectToAction("Index", "Admin");
        }

        //Hereglegch hasah function
        public IActionResult DeleteUser(string userid)
        {
            var user = _dbContext.Users.Find(userid);
            if (user == null)
            {
                return RedirectToAction("Index", "Admin");
            }

            _dbContext.Users.Remove(user);
            _dbContext.SaveChanges();

            return RedirectToAction("Index", "Admin");
        }

        //Zahialga hasah function
        public IActionResult DeleteOrder(string orderid)
        {
            var order = _dbContext.OrderDetails.Find(orderid);
            if(order == null)
            {
                return RedirectToAction("Index", "Admin");
            }

            _dbContext.OrderDetails.Remove(order);
            _dbContext.SaveChanges();

            return RedirectToAction("Index", "Admin");
        }
    }
}
