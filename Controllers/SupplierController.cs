using InventoryHub.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace InventoryHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController(InventoryDbContext _context) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<Supplier>>> GetAllSupplier()
        {
            return Ok(await _context.Suppliers.ToListAsync());
        }

        [HttpGet("{SupplierId}")]
        public async Task<ActionResult<List<Supplier>>> GetSupplierById(Guid SupplierId)
        {
            var supplier = await _context.Suppliers.FindAsync(SupplierId);

            if (supplier == null) return NotFound();

            return Ok(supplier);
        }


        [HttpPost]

        public async Task<ActionResult<Supplier>> CreateSupplier(Supplier SupplierData)
        {
            var supplierEmail = await _context.Suppliers.FirstOrDefaultAsync(s => s.Email == SupplierData.Email);
            var supplierId = await _context.Suppliers.FindAsync(SupplierData.Id);


            if (supplierId is not null) return Conflict(new { success = false, message = "supllier already exist" });
            if (supplierEmail is not null) return Conflict(new {success = false, message = "this supplier email already exist"});


            var NewSupplier = new Supplier
            {
                Id = SupplierData.Id,
                Name = SupplierData.Name,
                Email = SupplierData.Email,
                Address = SupplierData.Address,
                PhoneNumber = SupplierData.PhoneNumber,

            };

            _context.Suppliers.Add(NewSupplier);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSupplierById), new { supplierId = NewSupplier.Id }, new { message = "Supplier Created", status = 201, Supplier = NewSupplier });
        }


    }
}
