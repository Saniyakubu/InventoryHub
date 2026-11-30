using InventoryHub.DTO;
using InventoryHub.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Service
{
    public interface ISupplierService
    {
        public Task<List<SupplierDTO>> GetAllSupplier();
        public Task<Supplier?> GetSupplierById(Guid SupplierId);

        public Task<SupplierDTO> CreateSupplier(CreateSupplierDTO SupplierData);
    }
}
