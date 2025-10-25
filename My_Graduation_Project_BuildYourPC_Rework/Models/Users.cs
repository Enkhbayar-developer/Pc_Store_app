using Microsoft.AspNetCore.Identity;

namespace My_Graduation_Project_BuildYourPC_Rework.Models
{
    public class Users : IdentityUser
    {
        public string FullName { get; set; }
    }
}
