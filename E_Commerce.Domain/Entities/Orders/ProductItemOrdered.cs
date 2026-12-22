namespace E_Commerce.Domain.Entities.Orders
{
    public class ProductItemOrdered
    {
        public int ProductId { get; set; }
        public string productName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
    }
}
