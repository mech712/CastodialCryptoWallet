using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Application.Exceptions;
using MediatR;
using OneOf;

namespace CastodialCryptoWallet.Application.UseCases.Commands.DepositUserBalance
{
    public class DepositUserBalanceCommand : IRequest<OneOf<NewBalanceDto, UserNotFoundException>>
    {
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
    }
}
