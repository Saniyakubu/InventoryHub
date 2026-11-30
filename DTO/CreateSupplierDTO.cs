namespace InventoryHub.DTO
{
    public class CreateSupplierDTO
    {

        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Address { get; set; }

        public string? PhoneNumber { get; set; }
    }
}
