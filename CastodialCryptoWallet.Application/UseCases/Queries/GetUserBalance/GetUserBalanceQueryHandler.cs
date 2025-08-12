using AutoMapper;
using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Application.Exceptions;
using CastodialCryptoWallet.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using OneOf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.UseCases.Queries.GetUserBalance
{
    internal class GetUserBalanceQueryHandler : IRequestHandler<GetUserBalanceQuery, OneOf<GetBalanceDto, UserNotFoundException>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetUserBalanceQueryHandler> _logger;

        public GetUserBalanceQueryHandler(IUserRepository userRepository, IMapper mapper, ILogger<GetUserBalanceQueryHandler> logger)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<OneOf<GetBalanceDto, UserNotFoundException>> Handle(GetUserBalanceQuery request, CancellationToken cancellationToken)
        {
            this._logger.LogInformation("Get balance started");
            var user = await this._userRepository.GetUserByGuidAsync(request.Id);

            if (user is null) 
            {
                return new UserNotFoundException();
            }

            var dto = this._mapper.Map<GetBalanceDto>(user);
            return dto;
        }
    }
}
