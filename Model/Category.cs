namespace InventoryHub.Model
{

    //[
    //    { "name": "Electronics", "description": "Phones, accessories, and gadgets" },
    //    { "name": "Groceries", "description": "Food and household staples" }
    //]
    public class Category
    {
        public Guid Id { set; get; } = Guid.NewGuid();
        public string Name { set; get; } = string.Empty;
        public string? Description { set; get; }


    }
}
