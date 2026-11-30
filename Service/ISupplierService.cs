using InventoryHub.DTO;
using InventoryHub.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Service
{
    public interface ISupplierService
    {
        public List<SupplierDTO> GetAllSupplier();
        public Supplier GetSupplierById(Guid SupplierId);

        public ActionResult<SupplierDTO> CreateSupplier(CreateSupplierDTO SupplierData);
    }
}
