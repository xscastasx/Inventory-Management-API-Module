using InventoryManagement.API.Interfaces.Auth;
using InventoryManagement.API.Models.Domain;
using Microsoft.AspNetCore.Identity;

namespace InventoryManagement.API.Services
{
    /// <summary>
    /// Class for passing the current Tenant Context accessing the DB
    /// </summary>
    public class TenantContext : ITenantContext
    {
        #region Fields
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<ApplicationUser> _userManager;
        private ApplicationUser _cachedUser;
        #endregion

        #region Constructor
        public TenantContext(
            IHttpContextAccessor httpContextAccessor,
            UserManager<ApplicationUser> userManager)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }
        #endregion

        #region Properties
        public ApplicationUser CurrentUser
        {
            get
            {
                if (_cachedUser != null)
                    return _cachedUser;

                var userId = _userManager.GetUserId(_httpContextAccessor.HttpContext.User);
                _cachedUser = _userManager.Users.FirstOrDefault(u => u.Id == userId);

                return _cachedUser;
            }
        }

        public Guid ClientId => CurrentUser.ClientId;
        #endregion
    }
}
