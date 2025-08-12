using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Application.Exceptions;
using MediatR;
using OneOf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.UseCases.Commands.WithdrawUserBalance
{
    public class WithdrawUserBalanceCommand : IRequest<OneOf<NewBalanceDto, UserNotFoundException, InsufficientFundsException>>
    {
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
    }
}
