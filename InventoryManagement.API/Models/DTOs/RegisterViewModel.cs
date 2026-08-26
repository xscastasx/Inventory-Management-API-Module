namespace InventoryManagement.API.Models.DTOs
{
    /// <summary>
    /// DTO for Registering an user
    /// </summary>
    public class RegisterViewModel
    {
        #region Properties
        public string ClientName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        #endregion
    }
}
