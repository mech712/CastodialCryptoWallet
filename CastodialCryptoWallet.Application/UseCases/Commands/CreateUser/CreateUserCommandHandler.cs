using AutoMapper;
using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Application.Interfaces;
using CastodialCryptoWallet.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.UseCases.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateUserCommandHandler> _logger;

        public CreateUserCommandHandler(IUserRepository userRepository, IMapper mapper, ILogger<CreateUserCommandHandler> logger)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            this._logger = logger;
        }

        public async Task<CreateUserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await this._userRepository.CreateUserAsync(request.Email);

            this._logger.LogInformation("User {user} was created", user);

            var dto = this._mapper.Map<CreateUserDto>(user);
            return dto;
        }
    }
}
