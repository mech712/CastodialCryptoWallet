using CastodialCryptoWallet.Application.UseCases.Commands.DepositUserBalance;
using FluentValidation;

namespace CastodialCryptoWallet.Api.Validators
{
    public class DepositUserBalanceCommandValidator : AbstractValidator<DepositUserBalanceCommand>
    {
        public DepositUserBalanceCommandValidator()
        {
            RuleFor(c => c.Amount)
                .NotNull()
                .GreaterThan(0)
                .WithMessage("Amount mush be greater 0");
        }
    }
}
