using CastodialCryptoWallet.Application.UseCases.Commands.WithdrawUserBalance;
using FluentValidation;

namespace CastodialCryptoWallet.Api.Validators
{
    public class WithdrawUserBalanceCommandValidator : AbstractValidator<WithdrawUserBalanceCommand>
    {
        public WithdrawUserBalanceCommandValidator() 
        {
            RuleFor(c => c.Amount)
                .NotNull()
                .GreaterThan(0)
                .WithMessage("Amount mush be greater 0");
        }
    }
}
