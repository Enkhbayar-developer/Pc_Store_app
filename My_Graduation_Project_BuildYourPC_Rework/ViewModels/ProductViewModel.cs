using System.ComponentModel.DataAnnotations;

namespace My_Graduation_Project_BuildYourPC_Rework.ViewModels
{
    public class ProductViewModel
    {
        [Required(ErrorMessage = "Барааны нэрийг оруулна уу.")]
        public string ProductName { get; set; }
        [Required(ErrorMessage = "Барааны мэдээлэлийг оруулна уу.")]
        public string ProductDescription { get; set; }
        [Required(ErrorMessage = "Барааны төрлийг оруулна уу.")]
        public string ProductType { get; set; }
        [Required(ErrorMessage = "Барааны брэнд оруулна уу.")]
        public string ProductBrand { get; set; }
        [Required(ErrorMessage = "Барааны ширхэгийн үнийн мэдээлэлийг оруулна уу.")]
        public int ProductPrice { get; set; }
        [Required(ErrorMessage = "Барааны тоо ширхэгийг оруулна уу.")]
        public int StockQuantity { get; set; }
        public IFormFile? ImageFile { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
