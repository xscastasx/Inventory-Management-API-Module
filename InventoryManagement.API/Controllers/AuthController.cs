#region Using
using InventoryManagement.API.Extensions;
using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Models.DTOs;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
#endregion

namespace InventoryManagement.API.Controllers
{
    /// <summary>
    /// Controller for Authorization and Authentication
    /// </summary>
    [ApiController]
    [Route("/api/auth")]
    public class AuthController : ControllerBase
    {
        #region Fields
        private readonly IUserService _service;
        #endregion

        #region Constructor
        public AuthController(IUserService service)
        {
            _service = service;
        }
        #endregion

        #region Endpoints
        /// <summary>
        /// Endpoint for creating an admin user
        /// </summary>
        /// <param name="model"></param>
        /// <returns>An ActionResult</returns>
        [HttpPost]
        public async Task<IActionResult> CreateAdminUser([FromBody] RegisterViewModel model)
        {
           var result = await _service.CreateAdminAsync(model);
            return result.ToActionResult();
        }
        #endregion
    }
}
