using System.ComponentModel.DataAnnotations;

namespace My_Graduation_Project_BuildYourPC_Rework.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Эмайл хаягаа оруулна уу!")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Нууц үгээ оруулна уу!")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Намайг сана")]
        public bool RememberMe { get; set; }
    }
}
