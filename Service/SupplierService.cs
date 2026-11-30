using InventoryHub.DTO;
using InventoryHub.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Service
{
    public class SupplierService(InventoryDbContext _Inventory) : ISupplierService
    {
       async Task<List<SupplierDTO>> ISupplierService.GetAllSupplier()
        {
            var allSuppliers = await _Inventory.Suppliers.Select(s => new SupplierDTO
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
            }).ToListAsync();

            return allSuppliers;

        }


        async Task<Supplier?> ISupplierService.GetSupplierById(Guid SupplierId)
        {
            var singleSupllier = await _Inventory.Suppliers.Where(s => s.Id == SupplierId).Select(s => new Supplier { 
                Id = s.Id,
                Name = s.Name,
                Address = s.Address,
                Email = s.Email,
                PhoneNumber = s.PhoneNumber
            }).FirstOrDefaultAsync();

            if (singleSupllier is null) return null;


            return  singleSupllier;
        }

        async Task<SupplierDTO> ISupplierService.CreateSupplier(CreateSupplierDTO SupplierData)
        {
            var emailExists = await _Inventory.Suppliers
                .AnyAsync(s => s.Email == SupplierData.Email);

            var supplier = new Supplier
            {
                Name = SupplierData.Name,
                Email = SupplierData.Email,
            };


            var suppl = new SupplierDTO
            {
                Id = supplier.Id,
                Name = supplier.Name,
                Email = supplier.Email,
            };


            
            _Inventory.Suppliers.Add(supplier);
            await _Inventory.SaveChangesAsync();

            return suppl;

        }

     
    }
}
