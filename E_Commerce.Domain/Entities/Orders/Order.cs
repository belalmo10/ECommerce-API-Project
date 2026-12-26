using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {
        public string PaymentIntentId { get; set; }
        public string BuyerEmail { get; set; } = default!;
        public OrderAddress ShipToAddress { get; set; } = default!;
        public ICollection<OrderItem> Items { get; set; } = [];
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public decimal SubTotal { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public int DeliveryMethodId { get; set; }
        public decimal GetTotal() => SubTotal + (DeliveryMethod?.Price ?? 0);

        private Order()
        {

        }
        public Order(string paymentIntentId , string buyerEmail , OrderAddress shipToAddress , ICollection<OrderItem> items , DeliveryMethod deliveryMethod , decimal subTotal)
        {
            PaymentIntentId = paymentIntentId;
            BuyerEmail = buyerEmail;
            ShipToAddress = shipToAddress;
            Items = items;
            DeliveryMethod = deliveryMethod;
            SubTotal = subTotal;
        }
    }
}
