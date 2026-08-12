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
    [Route("api/codefirst/suppliers")]
    public class CodeFirstSuppliersController : ControllerBase
    {
        private readonly WarehouseDbContext _context;
        private readonly IMapper _mapper;

        public CodeFirstSuppliersController(WarehouseDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _context.Suppliers.ToListAsync();
            var result = _mapper.Map<List<SupplierViewModel>>(suppliers);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);

            if (supplier == null)
                return NotFound();

            var result = _mapper.Map<SupplierViewModel>(supplier);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSupplierRequest request)
        {
            var supplier = new Supplier
            {
                SupplierId = Guid.NewGuid(),
                Name = request.Name,
                Country = request.Country,
                ContactEmail = request.ContactEmail,
                PhoneNumber = request.PhoneNumber,
                IsActive = true
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<SupplierViewModel>(supplier);
            return CreatedAtAction(nameof(GetById), new { id = supplier.SupplierId }, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deactivate([FromRoute] Guid id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);

            if (supplier == null)
                return NotFound();

            supplier.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
