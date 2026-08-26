using InventoryManagement.API.Models;
using InventoryManagement.API.Models.DTOs;
using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.API.Interfaces.Auth
{
    public interface IUserService
    {
        Task<Result<IdentityResult>> CreateAdminAsync(RegisterViewModel model);
    }
}
