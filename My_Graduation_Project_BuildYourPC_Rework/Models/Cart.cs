namespace My_Graduation_Project_BuildYourPC_Rework.Models
{
    public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public decimal Total => Items.Sum(item => item.Total);
    }
}
