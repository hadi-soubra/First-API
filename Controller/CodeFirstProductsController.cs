using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using First_API.Data;
using First_API.Models;
using First_API.Contracts;
using First_API.ViewModels;

namespace First_API.Controllers
{
    [ApiController]
    [Route("api/codefirst/products")]
    public class CodeFirstProductsController : ControllerBase
    {
        private readonly WarehouseDbContext _context;
        private readonly IMapper _mapper;

        public CodeFirstProductsController(WarehouseDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _context.Products.ToListAsync();
            var result = _mapper.Map<List<ProductViewModel>>(products);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            var result = _mapper.Map<ProductViewModel>(product);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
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

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<ProductViewModel>(product);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, result);
        }

        [HttpPost("{id}/quantity")]
        public async Task<IActionResult> UpdateQuantity([FromRoute] Guid id, [FromBody] UpdateProductQuantityRequest request)
        {
            if (request.QuantityInStock < 0)
                return BadRequest("Quantity cannot be negative.");

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            product.QuantityInStock = request.QuantityInStock;
            product.LastUpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var result = _mapper.Map<ProductViewModel>(product);
            return Ok(result);
        }

        [HttpPost("{id}/price")]
        public async Task<IActionResult> UpdatePrice([FromRoute] Guid id, [FromBody] UpdateProductPriceRequest request)
        {
            if (request.Price <= 0)
                return BadRequest("Price must be greater than 0.");

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            product.Price = request.Price;
            product.LastUpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var result = _mapper.Map<ProductViewModel>(product);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Archive([FromRoute] Guid id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            product.IsArchived = true;
            product.LastUpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("{id}/assign-supplier/{supplierId}")]
        public async Task<IActionResult> AssignSupplier([FromRoute] Guid id, [FromRoute] Guid supplierId)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound("Product not found.");

            if (product.IsArchived)
                return BadRequest("Cannot assign a supplier to an archived product.");

            var supplier = await _context.Suppliers.FindAsync(supplierId);

            if (supplier == null)
                return NotFound("Supplier not found.");

            product.SupplierId = supplierId;
            product.SupplierName = supplier.Name;
            product.LastUpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var result = _mapper.Map<ProductViewModel>(product);
            return Ok(result);
        }

        [HttpPost("{id}/image")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadImage([FromRoute] Guid id, IFormFile file)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                return BadRequest("Only jpg and png files are allowed.");

            if (file.Length > 2 * 1024 * 1024)
                return BadRequest("File size must not exceed 2 MB.");

            var uploadsFolder = Path.Combine("wwwroot", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var image = new ProductImage
            {
                Id = Guid.NewGuid(),
                ProductId = id,
                FileName = fileName,
                FilePath = filePath
            };

            _context.ProductImages.Add(image);
            await _context.SaveChangesAsync();

            return Ok(image);
        }
    }
}
