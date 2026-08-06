using FluentValidation;
using InventoryManagement.API.Configuration;
using InventoryManagement.API.Interfaces;
using InventoryManagement.API.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace InventoryManagement.API.Validators
{
 
    public class RegisterViewModelValidator : AbstractValidator<RegisterViewModel>
    {
        private readonly IMessageCatalog _message;
        public RegisterViewModelValidator(IMessageCatalog message, UserManager<IdentityUser> userManager, IOptions<IdentityOptions> identityOptions)
        {
  
            _message = message;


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
    }
}
