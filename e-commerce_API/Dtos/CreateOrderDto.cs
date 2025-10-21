using System.ComponentModel.DataAnnotations;

namespace e_commerce_API.DTOs
{
    public class CreateOrderDto
    {
        [Required(ErrorMessage = "Customer ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Customer ID must be greater than 0.")]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Order must contain at least one product.")]
        [MinLength(1, ErrorMessage = "Order must contain at least one product.")]
        public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
    }

    public class OrderItemDto
    {
        [Required(ErrorMessage = "Product ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Product ID must be greater than 0.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
