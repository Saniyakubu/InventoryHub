namespace InventoryHub.Model
{

    //[
    //    { "name": "Electronics", "description": "Phones, accessories, and gadgets" },
    //    { "name": "Groceries", "description": "Food and household staples" }
    //]
    public class Category
    {
        public int Id { set; get; }
        public string Name { set; get; } = string.Empty;
        public string? Description { set; get; }


    }
}
