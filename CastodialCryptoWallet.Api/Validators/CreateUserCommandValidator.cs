using CastodialCryptoWallet.Application.UseCases.Commands.CreateUser;
using FluentValidation;

namespace CastodialCryptoWallet.Api.Validators
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator() 
        {
            RuleFor(cmd => cmd.Email)
                .NotEmpty()
                .EmailAddress();
        }
    }
}
