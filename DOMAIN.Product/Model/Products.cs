namespace PRODUCT.Domain.Model
{
    public class Products
    {
        public int Id { get; set; } 
        public string ProductName { get; set; }
        public decimal ProductPrize { get; set; }
        public int ProductQuantity { get; set; }
    }
}
