namespace InventoryHub.Model
{
    //[
    //    {
    //        "name": "Wireless Mouse",
    //        "sku": "ELEC-001",
    //        "description": "2.4GHz wireless optical mouse",
    //        "price": 8500,
    //        "costPrice": 6000,
    //        "quantityInStock": 40,
    //        "reorderLevel": 10,
    //        "categoryId": 1,
    //        "supplierId": 1
    //    },
    //    {
    //        "name": "Basmati Rice 5kg",
    //        "sku": "GROC-001",
    //        "description": "Long-grain parboiled basmati rice",
    //        "price": 9800,
    //        "costPrice": 8200,
    //        "quantityInStock": 60,
    //        "reorderLevel": 15,
    //        "categoryId": 2,
    //        "supplierId": 2
    //    }
    //]

    public class Product
    {
        public int Id { set; get; }
        public string Name { set; get; } = string.Empty;
        public string Sku { set; get; } = string.Empty;

        public string? Description { set; get; }

        public decimal Price { set; get; }

        public decimal CostPrice { set; get; }
        public int QuantityInStock { set; get; } 
        public int CategoryId { set; get; }

        public int SupplierId { set; get; }
        public bool IsDeleted { set; get; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }


        public Supplier? Supplier { get; set; }
        public Category? Category { get; set; }

    }
}
