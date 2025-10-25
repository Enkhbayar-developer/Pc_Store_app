using System.ComponentModel.DataAnnotations;

namespace My_Graduation_Project_BuildYourPC_Rework.ViewModels
{
    public class ProfileViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required]
        [Display(Name = "User Name")]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        //[Display(Name = "Profile Picture")]
        //public IFormFile ProfilePicture { get; set; }
    }
}
