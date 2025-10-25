using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace My_Graduation_Project_BuildYourPC_Rework.Models
{
    public class OrderDetails
    {
        [Key]
        public int id { get; set; }
        public int Amount { get; set; }
        public string OrderNumber { get; set; }
        [Required(ErrorMessage = "Add phone number.")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "Add your district to deliver.")]
        public string ShipDistrict { get; set; }
        [Required(ErrorMessage = "Add your commitee to deliver.")]
        public string ShipCommitee { get; set; }
        [Required(ErrorMessage = "Add your address to deliver.")]
        public string ShipAddress { get; set; }
        public string Process { get; set; }
        public DateTime PaymentDate { get; set; }
        [Required]
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public Users User { get; set; }
    }
}
