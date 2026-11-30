namespace InventoryHub.Model
{
    //[
    //    {
    //    "name": "TechHub Nigeria Ltd",
    //    "email": "sales@techhub.ng",
    //    "phone": "+234 801 234 5678",
    //    "address": "12 Computer Village, Ikeja, Lagos"
    //    },
    //    {
    //    "name": "FreshMart Wholesale",
    //    "email": "orders@freshmart.ng",
    //    "phone": "+234 802 345 6789",
    //    "address": "5 Mile 12 Market Road, Ketu, Lagos"
    //    }
    //]

    public class Supplier
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Address { get; set; }

        public string? PhoneNumber { get; set; }

    }
}
