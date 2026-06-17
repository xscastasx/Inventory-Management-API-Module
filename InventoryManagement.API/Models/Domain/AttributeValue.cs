namespace InventoryManagement.API.Models.Domain;

public class AttributeValue
{
    public int Id { get; set; } //Primary Ket

    public int ProductId { get; set; } //Foreign Key
    public Product Product { get; set; }

    public int AttributeDefinitionId { get; set; } //Foreign Key
    public AttributeDefinition AttributeDefinition { get; set; }

    public string Value { get; set; } //Required

    public decimal? ValueNumber { get; set; }
    public bool? ValueBoolean { get; set; }
    public DateTime? ValueDate { get; set; }
}
