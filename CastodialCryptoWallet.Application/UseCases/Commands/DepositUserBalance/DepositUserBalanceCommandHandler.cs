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

namespace CastodialCryptoWallet.Application.UseCases.Commands.DepositUserBalance
{
    public class DepositUserBalanceCommandHandler : IRequestHandler<DepositUserBalanceCommand, OneOf<NewBalanceDto, UserNotFoundException>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<DepositUserBalanceCommandHandler> _logger;

        public DepositUserBalanceCommandHandler(ITransactionRepository transactionRepository, IUnitOfWork unitOfWork, IUserRepository userRepository, ILogger<DepositUserBalanceCommandHandler> logger)
        {
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<OneOf<NewBalanceDto, UserNotFoundException>> Handle(DepositUserBalanceCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Deposit started {userId} {amount}", request.UserId, request.Amount);
            await _unitOfWork.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);

            var user = await this._userRepository.GetUserByGuidAsync(request.UserId);

            if (user is null)
            {
                await _unitOfWork.RollbackAsync();
                return new UserNotFoundException();
            }

            await this._transactionRepository.CreateTransaction(user, Domain.Enums.TransactionType.DEPOSIT, request.Amount);
            await this._userRepository.UpdateBalanceAsync(request.UserId, request.Amount);

            await this._unitOfWork.CommitAsync();

            var newBalance = (await this._userRepository.GetUserByGuidAsync(user.Id)).Balance;
            
            _logger.LogInformation("Deposit finished {userId} {newBalance}", request.UserId, newBalance);
            
            return new NewBalanceDto { UserId = user.Id, NewBalance = newBalance };
        }
    }
}
