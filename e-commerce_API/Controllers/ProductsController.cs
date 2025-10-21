using e_commerce_API.DTOs;
using e_commerce_API.Models;
using e_commerce_API.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace e_commerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Retrieve a list of all products
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var products = await _unitOfWork.Products.GetAllAsync(asNoTracking: true);
            
            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock
            });

            return Ok(productDtos);
        }

        /// <summary>
        /// Retrieve details of a specific product by its ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _unitOfWork.Products.GetFirstOrDefaultAsync(
                filter: p => p.Id == id,
                asNoTracking: true
            );

            if (product == null)
            {
                return NotFound(new { message = $"Product with ID {id} does not exist." });
            }

            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock
            };

            return Ok(productDto);
        }

        /// <summary>
        /// Create a new product
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if product name already exists
            var existingProduct = await _unitOfWork.Products.GetFirstOrDefaultAsync(
                filter: p => p.Name == productDto.Name
            );
            
            if (existingProduct != null)
            {
                return BadRequest(new { message = "A product with this name already exists." });
            }

            var product = new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                Stock = productDto.Stock
            };

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            var responseDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock
            };

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, responseDto);
        }

        /// <summary>
        /// Update an existing product
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingProduct = await _unitOfWork.Products.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound(new { message = $"Product with ID {id} does not exist." });
            }

            // Update properties
            existingProduct.Name = productDto.Name;
            existingProduct.Description = productDto.Description;
            existingProduct.Price = productDto.Price;
            existingProduct.Stock = productDto.Stock;

            _unitOfWork.Products.Update(existingProduct);
            await _unitOfWork.SaveChangesAsync();

            var responseDto = new ProductDto
            {
                Id = existingProduct.Id,
                Name = existingProduct.Name,
                Description = existingProduct.Description,
                Price = existingProduct.Price,
                Stock = existingProduct.Stock
            };

            return Ok(new { message = "Product updated successfully.", product = responseDto });
        }

        /// <summary>
        /// Delete a product by its ID
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            // Get product with order items in single query
            var product = await _unitOfWork.Products.GetFirstOrDefaultAsync(
                filter: p => p.Id == id,
                includeProperties: "OrderItems"
            );
            
            if (product == null)
            {
                return NotFound(new { message = $"Product with ID {id} does not exist." });
            }

            // Check if product is used in any orders
            if (product.OrderItems != null && product.OrderItems.Any())
            {
                return BadRequest(new { message = "Cannot delete product that exists in orders." });
            }

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync();

            return Ok(new { message = "Product deleted successfully." });
        }
    }
}
