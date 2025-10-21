using  System.ComponentModel.DataAnnotations.Schema;

namespace e_commerce_API.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public double TotalPrice { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public Customer? Customer { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }

    public enum OrderStatus
    {
        Pending = 1,      // Order created, awaiting payment
        Paid = 2,         // Payment confirmed
        Processing = 3,   // Being prepared for shipment
        Shipped = 4,      // On the way
        Delivered = 5,    // Received by customer
        Cancelled = 6     // Order cancelled
    }
}
