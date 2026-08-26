using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using InventoryManagement.API.Models.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace InventoryManagement.API.Validators
{
    /// <summary>
    /// Fluent Validation for Register View Model
    /// </summary>
    public class RegisterViewModelValidator : AbstractValidator<RegisterViewModel>
    {
        #region Fields
        private readonly IMessageCatalog _message;
        private readonly UsersDbContext _db;
        #endregion

        #region Constructor
        public RegisterViewModelValidator(IMessageCatalog message, UserManager<ApplicationUser> userManager, 
            IOptions<IdentityOptions> identityOptions, UsersDbContext db)
        {
            _db = db;
            _message = message;

            RuleFor(x => x.ClientName)
            .NotEmpty().WithMessage(_message.EmptyString("Company name"))
            .MustAsync(async (name, ct) =>
            {
                return !await _db.Clients.AnyAsync(c => c.Name == name, ct);
            })
            .WithMessage(_message.EntityNameExists("Tenant"));

            RuleFor(x => x.Email).NotEmpty().WithMessage(_message.EmptyString("Email"))
                .EmailAddress().WithMessage(_message.InvalidEmail("email"))
                .MustAsync(async (email, ct) =>
                {
                    var user = await userManager.FindByEmailAsync(email);
                    return user == null;
                })
                .WithMessage(_message.RegisteredEmail("Email"));

            RuleFor(x => x.Password).NotEmpty().WithMessage(_message.EmptyString("Password"));

            RuleFor(x => x.ConfirmPassword).NotEmpty().WithMessage(_message.EmptyString("Confirm password"))
                .Equal(x => x.Password).WithMessage(_message.NoMatch("Passwords"));
        }
        #endregion
    }
}
