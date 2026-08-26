using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;

namespace InventoryManagement.API.Models.DTOs.Attributes
{
    /// <summary>
    /// DTO used for Updating an Attribute Definition
    /// </summary>
    public class AttributeDefinitionUpdateDTO : IHasNameUpdate
    {
        #region Properties 
        public int Id { get; }
        public Guid ClientId { get; }
        public Client client { get; }
        public string? Name { get; set; }
        public string? DataType { get; set; }
        public bool? IsRequired {  get; set; }
        public int ProductTypeId { get; set; }
        #endregion
    }
}
