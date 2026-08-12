using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using First_API.Models.DbFirst;

namespace First_API.Controllers
{
    [ApiController]
    [Route("api/dbfirst/products")]
    public class DbFirstProductsController : ControllerBase
    {
        private readonly WarehouseDbFirstContext _context;

        public DbFirstProductsController(WarehouseDbFirstContext context)
        {
            _context = context;
        }

        // 1. Get all products of a specific supplier (sorted by CreatedAt asc/desc)
        [HttpGet("by-supplier")]
        public async Task<IActionResult> GetBySupplier([FromQuery] string supplierName, [FromQuery] string sort = "desc")
        {
            var query = _context.Products
                .Where(p => p.SupplierName != null && p.SupplierName.ToLower().Contains(supplierName.ToLower()));

            query = sort.ToLower() == "asc"
                ? query.OrderBy(p => p.CreatedAt)
                : query.OrderByDescending(p => p.CreatedAt);

            var products = await query.ToListAsync();

            return Ok(products);
        }

        // 2. Group products by expiry year
        [HttpGet("group-by-expiry-year")]
        public async Task<IActionResult> GroupByExpiryYear()
        {
            var groups = await _context.Products
                .Where(p => p.ExpiryDate != null)
                .GroupBy(p => p.ExpiryDate!.Value.Year)
                .Select(g => new
                {
                    ExpiryYear = g.Key,
                    Count = g.Count(),
                    Products = g.ToList()
                })
                .ToListAsync();

            return Ok(groups);
        }

        // 3. Group products by expiry year and supplier country
        [HttpGet("group-by-expiry-and-country")]
        public async Task<IActionResult> GroupByExpiryYearAndCountry()
        {
            var groups = await _context.Products
                .Where(p => p.ExpiryDate != null && p.Supplier != null)
                .Include(p => p.Supplier)
                .GroupBy(p => new { ExpiryYear = p.ExpiryDate!.Value.Year, Country = p.Supplier!.Country })
                .Select(g => new
                {
                    ExpiryYear = g.Key.ExpiryYear,
                    Country = g.Key.Country,
                    Count = g.Count(),
                    Products = g.ToList()
                })
                .ToListAsync();

            return Ok(groups);
        }

        // 4. Get total number of products
        [HttpGet("count")]
        public async Task<IActionResult> GetCount()
        {
            var count = await _context.Products.CountAsync();

            return Ok(new { totalProducts = count });
        }

        // 5. Pagination
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var totalCount = await _context.Products.CountAsync();

            var products = await _context.Products
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                totalCount,
                pageNumber,
                pageSize,
                totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                products
            });
        }
    }
}
