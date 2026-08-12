using Microsoft.AspNetCore.Mvc;
using First_API.Models;
using First_API.Data;
using First_API.Contracts;
using First_API.Services;

namespace First_API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly SupplierService _supplierService;

        public ProductsController(SupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        // 1. Get all products
        [HttpGet]
        public IActionResult GetAll([FromQuery] bool onlyAvailable = false)
        {
            var products = FakeWarehouseStore.Products.AsQueryable();

            if (onlyAvailable)
            {
                products = products.Where(p => p.QuantityInStock > 0);
            }

            var result = products.OrderByDescending(p => p.CreatedAt).ToList();

            return Ok(result);
        }

        // 2. Get product by id
        [HttpGet("{id}")]
        public IActionResult GetProductByID([FromRoute] Guid id)
        {
            var product = FakeWarehouseStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // 3. Search products
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? name, [FromQuery] string? supplier)
        {
            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(supplier))
            {
                return BadRequest("At least one search parameter must be provided.");
            }

            var products = FakeWarehouseStore.Products.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                products = products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(supplier))
            {
                products = products.Where(p => p.SupplierName.Contains(supplier, StringComparison.OrdinalIgnoreCase));
            }

            return Ok(products.ToList());
        }

        // 4. Create product
        [HttpPost]
        public IActionResult Create([FromBody] CreateProductRequest request)
        {
            if (FakeWarehouseStore.Products.Any(p => p.SKU == request.SKU))
            {
                return BadRequest("A product with this SKU already exists.");
            }

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                SKU = request.SKU,
                Description = request.Description,
                Price = request.Price,
                QuantityInStock = request.QuantityInStock,
                SupplierName = request.SupplierName,
                ExpiryDate = request.ExpiryDate,
                IsArchived = false,
                CreatedAt = DateTime.UtcNow,
                LastUpdatedAt = DateTime.UtcNow
            };

            FakeWarehouseStore.Products.Add(product);

            return CreatedAtAction(nameof(GetProductByID), new { id = product.Id }, product);
        }

        // 5. Update quantity
        [HttpPost("{id}/quantity")]
        public IActionResult UpdateQuantity([FromRoute] Guid id, [FromBody] UpdateProductQuantityRequest request)
        {
            if (request.QuantityInStock < 0)
            {
                return BadRequest("Quantity cannot be negative.");
            }

            var product = FakeWarehouseStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            product.QuantityInStock = request.QuantityInStock;
            product.LastUpdatedAt = DateTime.UtcNow;

            return Ok(product);
        }

        // 6. Update price
        [HttpPost("{id}/price")]
        public IActionResult UpdatePrice([FromRoute] Guid id, [FromBody] UpdateProductPriceRequest request)
        {
            if (request.Price <= 0)
            {
                return BadRequest("Price must be greater than 0.");
            }

            var product = FakeWarehouseStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var oldPrice = product.Price;
            product.Price = request.Price;
            product.LastUpdatedAt = DateTime.UtcNow;

            Console.WriteLine($"Price updated for '{product.Name}': {oldPrice} -> {request.Price}");

            return Ok(product);
        }

        // 7. Upload image
        [HttpPost("{id}/image")]
        [Consumes("multipart/form-data")]
        public IActionResult UploadImage([FromRoute] Guid id, IFormFile file)
        {
            var product = FakeWarehouseStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("Only jpg and png files are allowed.");
            }

            if (file.Length > 2 * 1024 * 1024)
            {
                return BadRequest("File size must not exceed 2 MB.");
            }

            var uploadsFolder = Path.Combine("wwwroot", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            var image = new ProductImage
            {
                ProductId = id,
                FileName = fileName,
                FilePath = filePath
            };

            return Ok(image);
        }

        // 8. Delete product (soft delete)
        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute] Guid id)
        {
            var product = FakeWarehouseStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            product.IsArchived = true;

            return NoContent();
        }

        // 9. Get warehouse server time
        [HttpGet("server-time")]
        public IActionResult GetServerTime([FromHeader(Name = "Accept-Language")] string? language)
        {
            var culture = language switch
            {
                "fr-FR" => new System.Globalization.CultureInfo("fr-FR"),
                "ar-LB" => new System.Globalization.CultureInfo("ar-LB"),
                _ => new System.Globalization.CultureInfo("en-US")
            };

            var formattedDate = DateTime.Now.ToString("F", culture);

            return Ok(new { serverTime = formattedDate, language = culture.Name });
        }

        // 10. Assign supplier to product
        [HttpPost("{id}/assign-supplier/{supplierId}")]
        public IActionResult AssignSupplier([FromRoute] Guid id, [FromRoute] Guid supplierId)
        {
            var product = FakeWarehouseStore.Products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound("Product not found.");
            }

            if (product.IsArchived)
            {
                return BadRequest("Cannot assign a supplier to an archived product.");
            }

            var supplier = _supplierService.GetById(supplierId);

            if (supplier == null)
            {
                return NotFound("Supplier not found.");
            }

            product.SupplierName = supplier.Name;
            product.LastUpdatedAt = DateTime.UtcNow;

            return Ok(product);
        }
    }
}
