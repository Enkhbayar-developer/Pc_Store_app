using System.Diagnostics;
using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using My_Graduation_Project_BuildYourPC_Rework.Data;
using My_Graduation_Project_BuildYourPC_Rework.Models;

namespace My_Graduation_Project_BuildYourPC_Rework.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDBContext _dbContext;

        public HomeController(ILogger<HomeController> logger, AppDBContext dbContext)
        {
            _logger = logger;
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public IActionResult Privacy()
        {
            return View();
        }


        //Buh buteegdehuuniig haruulah heseg
        [HttpGet]
        public IActionResult Productdisplay(int page=1)
        {
            var products = _dbContext.Products.OrderByDescending(p => p.ProductPrice).ToList();

            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;

            //return View(products);

            return View(data);
        }

        [HttpGet]
        public IActionResult ProductInfo(int productid)
        {
            var product = _dbContext.Products.FirstOrDefault(p => p.ID == productid);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }


        //Haih function
        public async Task<IActionResult> Search(string searchString, int page=1)
        {
            var products = _dbContext.Products.Where(p => p.ProductName.Contains(searchString) || p.ProductBrand.Contains(searchString) || p.ProductType.Contains(searchString)).ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }
            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        //Computers
        [HttpGet]
        public async Task<IActionResult> Computer(int page=1)
        {
            var products = _dbContext.Products.Where(p=>p.ProductType == "Computer").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> GamingPC(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Computer" && p.ProductBrand == "GamingPC").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> OfficePC(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Computer" && p.ProductBrand == "OfficePC").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        //Graphics Card
        [HttpGet]
        public async Task<IActionResult> GraphicsCard(int page=1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "GraphicsCard").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> NvidiaGPU(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "GraphicsCard" && p.ProductBrand == "Nvidia").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> AMDGPU(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "GraphicsCard" && p.ProductBrand == "AMD").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> IntelGPU(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "GraphicsCard" && p.ProductBrand == "Intel").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        //CPU
        [HttpGet]
        public async Task<IActionResult> CPU(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "CPU").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> IntelCPU(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "CPU" && p.ProductBrand == "Intel").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> AMDCPU(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "CPU" && p.ProductBrand == "AMD").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        //Components
        [HttpGet]
        public async Task<IActionResult> CPUFan(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "CPUFan").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> MotherBoard(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "MotherBoard").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> RAM(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "RAM").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> SSD(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "SSD").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> HDD(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "HDD").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> PowerSupply(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "PowerSupply").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Case(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Case").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        //Accessories
        [HttpGet]
        public async Task<IActionResult> Monitor(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Monitor").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }
        [HttpGet]
        public async Task<IActionResult> Mouse(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Mouse").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Keyboard(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Keyboard").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Headset(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Headset").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> MousePad(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "MousePad").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Microphone(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Microphone").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> WebCamera(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "WebCamera").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Speaker(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Speaker").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Controller(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Controller").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        //Others
        [HttpGet]
        public async Task<IActionResult> Software(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Software").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> ConsoleGame(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "ConsoleGame").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Programm(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Programm").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> ExternalHard(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "ExternalHard").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> CaseFan(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "CaseFan").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> FanControl(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "FanControl").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> ThermalPaste(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "ThermalPaste").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        //Other devices
        [HttpGet]
        public async Task<IActionResult> Notebook(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Notebook").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Console(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Console").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Tablet(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Tablet").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> Phone(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "Phone").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }

        [HttpGet]
        public async Task<IActionResult> MobileAccessories(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductType == "MobileAccessories").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        //Brands
        [HttpGet]
        public async Task<IActionResult> Acer(int page = 1)
        {
            var products = _dbContext.Products.Where(p => p.ProductBrand == "Acer").ToList();
            const int pageSize = 24;
            if (page < 1)
            {
                page = 1;
            }

            int recsCount = products.Count();

            var pager = new Pager(recsCount, page, pageSize);

            int recSkip = (page - 1) * pageSize;

            var data = products.Skip(recSkip).Take(pager.PageSize).ToList();

            this.ViewBag.Pager = pager;
            await Task.Delay(0);
            return View("Productdisplay", data);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
