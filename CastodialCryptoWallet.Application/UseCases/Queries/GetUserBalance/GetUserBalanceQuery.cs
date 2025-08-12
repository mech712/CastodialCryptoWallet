using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Application.Exceptions;
using MediatR;
using OneOf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.UseCases.Queries.GetUserBalance
{
    public class GetUserBalanceQuery : IRequest<OneOf<GetBalanceDto, UserNotFoundException>>
    {
        public Guid Id { get; set; }
    }
}
