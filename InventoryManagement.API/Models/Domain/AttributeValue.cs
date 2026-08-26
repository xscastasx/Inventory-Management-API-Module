namespace InventoryManagement.API.Models.Domain;

/// <summary>
/// Class that defines the Attribute Value model
/// </summary>
public class AttributeValue
{
    #region Properties 
    public int Id { get; set; } //Primary Key
    public Guid ClientId { get; set; }
    public Client Client { get; set; }

    public int ProductId { get; set; } //Foreign Key
    public Product Product { get; set; } //Value belong to a Product

    public int AttributeDefinitionId { get; set; } //Foreign Key
    public AttributeDefinition AttributeDefinition { get; set; }

    public string Value { get; set; } //Required

    public decimal? ValueNumber { get; set; }
    public bool? ValueBoolean { get; set; }
    public DateTime? ValueDate { get; set; }
    #endregion
}
