using InventoryManagement.API.Configuration;
using InventoryManagement.API.Extensions;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs;
using InventoryManagement.API.Services;
using InventoryManagement.API.Validators;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("/api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _service;
        public AuthController(UserService service)
        {
            _service = service;
        }
        /// <summary>
        /// Endpoint for creating an admin user
        /// </summary>
        /// <param name="model"></param>
        /// <returns>Result.IdentityResult</returns>
        [HttpPost]
        public async Task<IActionResult> CreateAdminUser([FromBody] RegisterViewModel model)
        {
           var result = await _service.CreateAdminAsync(model);
            return result.ToActionResult();
        }
    }
}
