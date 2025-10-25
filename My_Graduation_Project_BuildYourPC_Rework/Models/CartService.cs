namespace My_Graduation_Project_BuildYourPC_Rework.Models
{
    public class CartService
    {
        private List<CartItem> _cart = new List<CartItem>();

        public void AddToCart(Products product, int quantity)
        {
            var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ID);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _cart.Add(new CartItem
                {
                    ProductId = product.ID,
                    ProductName = product.ProductName,
                    Quantity = quantity
                });
            }
        }

        public List<CartItem> GetCartItems() => _cart;

        public void ClearCart() => _cart.Clear();
    }
}
