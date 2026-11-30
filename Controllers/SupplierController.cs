using InventoryHub.DTO;
using InventoryHub.Model;
using InventoryHub.Service;
using Microsoft.AspNetCore.Mvc;

namespace InventoryHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController(ISupplierService _context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Supplier>>> GetAll()
        {
            var allSuppliers = await _context.GetAllSupplier();

            return Ok(allSuppliers);
        }

        [HttpGet("{SupplierId}")]
        public async Task<ActionResult<List<Supplier>>> GetById(Guid SupplierId)
        {
            var supplier = await _context.GetSupplierById(SupplierId);

            if (supplier == null) return NotFound();

            return Ok(supplier);
        }


        [HttpPost]

        [HttpPost]
        public async Task<IActionResult> CreateSupplier(CreateSupplierDTO supplierData)
        {
            var newSupplier = await _context.CreateSupplier(supplierData);

            if (newSupplier is null)
                return Conflict(new { message = "Supplier already exists" });

            return CreatedAtAction(
                nameof(GetById),
                new { supplierId = newSupplier.Id },
                new { message = "Supplier created", data = newSupplier });
        }


    }
}
