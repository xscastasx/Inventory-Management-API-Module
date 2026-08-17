using InventoryManagement.API.Configuration;
using InventoryManagement.API.Helpers;
using InventoryManagement.API.Models;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs;
using InventoryManagement.API.Validators;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Services
{
    public class UserService
    {
        private readonly UsersDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RegisterViewModelValidator _validator;
        private readonly ServiceHelpers _helper;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserService(UsersDbContext db, UserManager<ApplicationUser> userManager, RegisterViewModelValidator validator, 
            ServiceHelpers helper, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _db = db;
            _validator = validator;
            _helper = helper;
            _roleManager = roleManager;
        }

        public async Task<Result<IdentityResult>> CreateAdminAsync(RegisterViewModel model) //This will create a "superuser" for a company, it is not for general employees!
        {
            var validation = await _validator.ValidateAsync(model);
            if (!validation.IsValid)
                return _helper.ValidationFailureFromFluent<IdentityResult>(validation);

            var client = new Client
            {
                Id = Guid.NewGuid(),
                Name = model.ClientName
            };

            _db.Clients.Add(client);
            await _db.SaveChangesAsync();

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                ClientId = client.Id,
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            await _userManager.AddToRoleAsync(user, "Admin");
            return Result<IdentityResult>.Success(result);
        }
    }
}
