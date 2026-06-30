namespace InventoryManagement.API.Models.Domain
{
    public class ValidationResult
    {
        public bool IsValid { get; set; } //If valid then true
        public List<string> Errors { get; set; } = new(); //Otherwise store errors here
    }
}

