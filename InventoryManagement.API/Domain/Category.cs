namespace InventoryManagement.API.Domain
{
    public class Category
    {
        public int Id { get; set; } //Primary Key
        public string Name { get; set; } = string.Empty; //Required and Unique
        public List<Product> Products { get; set; } = new(); //Products get from the database

        //This should probably contain some sort of reference to a ProductType
    }
}

