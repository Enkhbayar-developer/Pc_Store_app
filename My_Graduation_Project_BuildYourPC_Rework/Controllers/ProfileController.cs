using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using My_Graduation_Project_BuildYourPC_Rework.Models;
using My_Graduation_Project_BuildYourPC_Rework.ViewModels;

namespace My_Graduation_Project_BuildYourPC_Rework.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProfileController(
            UserManager<Users> userManager,
            IWebHostEnvironment webHostEnvironment)
        {
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var model = new ProfileViewModel
            {
                FullName = user.FullName,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.PhoneNumber = model.PhoneNumber;

            //if (model.ProfilePicture != null)
            //{
            //    // Handle profile picture upload
            //    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            //    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ProfilePicture.FileName;
            //    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            //    // Create directory if it doesn't exist
            //    if (!Directory.Exists(uploadsFolder))
            //    {
            //        Directory.CreateDirectory(uploadsFolder);
            //    }

            //    using (var fileStream = new FileStream(filePath, FileMode.Create))
            //    {
            //        await model.ProfilePicture.CopyToAsync(fileStream);
            //    }

            //    // Delete old profile picture if exists
            //    if (!string.IsNullOrEmpty(user.ProfilePicturePath))
            //    {
            //        string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, user.ProfilePicturePath);
            //        if (System.IO.File.Exists(oldFilePath))
            //        {
            //            System.IO.File.Delete(oldFilePath);
            //        }
            //    }

            //    user.ProfilePicturePath = Path.Combine("uploads", uniqueFileName);
            //}

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["StatusMessage"] = "Таны мэдээлэл амжилттай шинэчлэгдлээ.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}
