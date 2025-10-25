using System.ComponentModel.DataAnnotations;

namespace My_Graduation_Project_BuildYourPC_Rework.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Хэрэглэгчийн нэр оруулна уу.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Эмайл хаягаа оруулна уу.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "Нууц үг багадаа {2} ихдээ {1} оронтой байх боломжтой.")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword", ErrorMessage = "Нууц үг хоорондоо таарахгүй байна.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Нууц үгээ давтаж оруулна уу.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
