using System.ComponentModel.DataAnnotations;

namespace My_Graduation_Project_BuildYourPC_Rework.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Эмайл хаягаа оруулна уу.")]
        [EmailAddress]
        public string Email { get; set; }
    }
}
