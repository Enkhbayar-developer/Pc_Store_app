using System.ComponentModel.DataAnnotations;

namespace My_Graduation_Project_BuildYourPC_Rework.Models
{
    public class Products
    {
        [Key]
        public int ID { get; set; }
        [Required(ErrorMessage = "Барааны нэрийг оруулна уу.")]
        [DataType("nvarchar(100)")]
        public string ProductName { get; set; }
        [Required(ErrorMessage = "Барааны мэдээлэлийг оруулна уу.")]
        [DataType("nvarchar(max)")]
        public string ProductDescription { get; set; }
        [Required(ErrorMessage = "Барааны төрлийг оруулна уу.")]
        public string ProductType { get; set; }
        [Required(ErrorMessage = "Барааны брэнд оруулна уу.")]
        public string ProductBrand { get; set; }
        [Required(ErrorMessage = "Барааны ширхэгийн үнийн мэдээлэлийг оруулна уу.")]
        public int ProductPrice { get; set; }
        [Required(ErrorMessage = "Барааны тоо ширхэгийг оруулна уу.")]
        public int StockQuantity { get; set; }
        public string ImageFileName { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime ModifiedDate { get; set; }
    }
}
