using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.UseCases.Commands.CreateUser
{
    public class CreateUserCommand : IRequest<CreateUserDto>
    {
        public required string Email { get; set; }
    }
}
