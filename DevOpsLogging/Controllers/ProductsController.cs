using Microsoft.AspNetCore.Mvc;
using DevOpsLogging.Data;
using DevOpsLogging.Models;

namespace DevOpsLogging.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(AppDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(_context.Products.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            try
            {
                _context.Products.Add(product);

                _context.ActionLogs.Add(new ActionLog
                {
                    Action = "Create",
                    EntityName = "Product",
                    Description = "Product created: " + product.Name,
                    Timestamp = DateTime.Now
                });

                _context.SaveChanges();

                _logger.LogInformation("Product created: {ProductName}", product.Name);

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return StatusCode(500);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product product)
        {
            try
            {
                var existingProduct = _context.Products.Find(id);

                if (existingProduct == null)
                    return NotFound();

                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;

                _context.ActionLogs.Add(new ActionLog
                {
                    Action = "Update",
                    EntityName = "Product",
                    Description = "Product updated: " + existingProduct.Name,
                    Timestamp = DateTime.Now
                });

                _context.SaveChanges();

                _logger.LogInformation("Product updated: {ProductId}", id);

                return Ok(existingProduct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product");
                return StatusCode(500);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            try
            {
                var product = _context.Products.Find(id);

                if (product == null)
                    return NotFound();

                _context.Products.Remove(product);

                _context.ActionLogs.Add(new ActionLog
                {
                    Action = "Delete",
                    EntityName = "Product",
                    Description = "Product deleted: " + product.Name,
                    Timestamp = DateTime.Now
                });

                _context.SaveChanges();

                _logger.LogInformation("Product deleted: {ProductId}", id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product");
                return StatusCode(500);
            }
        }
    }
}