using Microsoft.AspNetCore.Mvc;
using First_API.Contracts;
using First_API.Services;

namespace First_API.Controllers
{
    [ApiController]
    [Route("api/suppliers")]
    public class SuppliersController : ControllerBase
    {
        private readonly SupplierService _supplierService;

        public SuppliersController(SupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var suppliers = _supplierService.GetAll();
            return Ok(suppliers);
        }

        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] Guid id)
        {
            var supplier = _supplierService.GetById(id);

            if (supplier == null)
            {
                return NotFound();
            }

            return Ok(supplier);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateSupplierRequest request)
        {
            var supplier = _supplierService.Create(request);
            return CreatedAtAction(nameof(GetById), new { id = supplier.SupplierId }, supplier);
        }

        [HttpDelete("{id}")]
        public IActionResult Deactivate([FromRoute] Guid id)
        {
            var result = _supplierService.Deactivate(id);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
