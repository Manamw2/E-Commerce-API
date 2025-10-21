using e_commerce_API.DTOs;
using e_commerce_API.Models;
using e_commerce_API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace e_commerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrdersController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Create a new order with multiple products
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto orderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Verify customer exists
            var customer = await _unitOfWork.Customers.GetByIdAsync(orderDto.CustomerId);
            if (customer == null)
            {
                return BadRequest(new { message = $"Customer with ID {orderDto.CustomerId} does not exist." });
            }

            // Get all product IDs from the order
            var productIds = orderDto.OrderItems.Select(oi => oi.ProductId).ToList();

            // Fetch all products in one query
            var products = (await _unitOfWork.Products.GetAllAsync(
                filter: p => productIds.Contains(p.Id)
            )).ToList();

            // Check if all products exist
            if (products.Count != productIds.Distinct().Count())
            {
                var missingIds = productIds.Except(products.Select(p => p.Id)).ToList();
                return BadRequest(new { message = $"Product(s) with ID(s) {string.Join(", ", missingIds)} do not exist." });
            }

            // Create a dictionary for quick product lookup
            var productDict = products.ToDictionary(p => p.Id);

            // Validate stock and calculate total price using Select
            var orderItemsWithPrices = orderDto.OrderItems.Select(item =>
            {
                var product = productDict[item.ProductId];
                
                if (product.Stock < item.Quantity)
                {
                    return new { Success = false, Message = $"Product '{product.Name}' does not have sufficient stock. Available: {product.Stock}, Requested: {item.Quantity}", Item = (OrderItem?)null };
                }

                return new 
                { 
                    Success = true, 
                    Message = string.Empty,
                    Item = (OrderItem?)new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    }
                };
            }).ToList();

            // Check if any validation failed
            var failedItem = orderItemsWithPrices.FirstOrDefault(x => !x.Success);
            if (failedItem != null)
            {
                return BadRequest(new { message = failedItem.Message });
            }

            // Calculate total price
            var totalPrice = orderDto.OrderItems.Sum(item => productDict[item.ProductId].Price * item.Quantity);

            // Create the order
            var order = new Order
            {
                CustomerId = orderDto.CustomerId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending,
                TotalPrice = totalPrice,
                OrderItems = orderItemsWithPrices.Select(x => x.Item!).ToList()
            };

            // Update stock for all products using Select
            var stockUpdates = orderDto.OrderItems.Select(item =>
            {
                var product = productDict[item.ProductId];
                product.Stock -= item.Quantity;
                return product;
            }).ToList();

            // Update all products
            _unitOfWork.Products.UpdateRange(stockUpdates);

            // Add order
            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            // Create response DTO
            var orderResponseDto = new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                CustomerName = customer.Name,
                OrderDate = order.OrderDate,
                Status = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                OrderItems = order.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity
                }).ToList()
            };

            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, orderResponseDto);
        }

        /// <summary>
        /// Retrieve details of a specific order by its ID
        /// Returns order id, customer name, order status, and number of products
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDetailsDto>> GetOrderById(int id)
        {
            var order = await _unitOfWork.Orders.GetFirstOrDefaultAsync(
                filter: o => o.Id == id,
                includeProperties: "Customer,OrderItems.Product",
                asNoTracking: true
            );

            if (order == null)
            {
                return NotFound(new { message = $"Order with ID {id} does not exist." });
            }

            var orderDetailsDto = new OrderDetailsDto
            {
                OrderId = order.Id,
                CustomerName = order.Customer?.Name ?? "Unknown",
                OrderDate = order.OrderDate,
                OrderStatus = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                NumberOfProducts = order.OrderItems?.Count ?? 0
            };

            return Ok(orderDetailsDto);
        }

        /// <summary>
        /// Update the status of an order to the next stage
        /// Status progression: Pending → Paid → Processing → Shipped → Delivered
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<ActionResult> UpdateOrderStatus(int id)
        {
            // Get order with current status before update
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            
            if (order == null)
            {
                return NotFound(new { message = $"Order with ID {id} does not exist." });
            }

            if (order.Status == OrderStatus.Delivered)
            {
                return BadRequest(new { message = "Order is already delivered. No more status transitions allowed." });
            }

            var oldStatus = order.Status;

            var newStatus = await _unitOfWork.Orders.UpdateOrderStatusAsync(id);

            if (newStatus == null)
            {
                return BadRequest(new { message = "Failed to update order status." });
            }

            await _unitOfWork.SaveChangesAsync();

            return Ok(new 
            { 
                message = "Order status updated successfully.", 
                orderId = id, 
                oldStatus = oldStatus.ToString(),
                newStatus = newStatus.ToString()
            });
        }
    }
}
