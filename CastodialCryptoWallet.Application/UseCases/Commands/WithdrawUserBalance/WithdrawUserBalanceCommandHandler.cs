using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Application.Exceptions;
using CastodialCryptoWallet.Application.Interfaces;
using CastodialCryptoWallet.Application.UseCases.Commands.DepositUserBalance;
using MediatR;
using Microsoft.Extensions.Logging;
using OneOf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.UseCases.Commands.WithdrawUserBalance
{
    internal class WithdrawUserBalanceCommandHandler : IRequestHandler<WithdrawUserBalanceCommand, OneOf<NewBalanceDto, UserNotFoundException, InsufficientFundsException>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUserRepository _userRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<WithdrawUserBalanceCommandHandler> _logger;

        public WithdrawUserBalanceCommandHandler(ITransactionRepository transactionRepository, IUnitOfWork unitOfWork, IUserRepository userRepository, ILogger<WithdrawUserBalanceCommandHandler> logger)
        {
            _transactionRepository = transactionRepository;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            this._logger = logger;
        }

        public async Task<OneOf<NewBalanceDto, UserNotFoundException, InsufficientFundsException>> Handle(WithdrawUserBalanceCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Withdraw started {userId} {amount}", request.UserId, request.Amount);
            await _unitOfWork.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);

            var user = await this._userRepository.GetUserByGuidAsync(request.UserId);

            if(user is null)
            {
                await _unitOfWork.RollbackAsync();
                return new UserNotFoundException();
            }

            if (user.Balance < request.Amount)
            {
                await _unitOfWork.RollbackAsync();
                return new InsufficientFundsException();
            }

            await this._transactionRepository.CreateTransaction(user, Domain.Enums.TransactionType.WITHDRAW, request.Amount);
            await this._userRepository.UpdateBalanceAsync(request.UserId, -request.Amount);

            await this._unitOfWork.CommitAsync();

            var newBalance = (await this._userRepository.GetUserByGuidAsync(user.Id)).Balance;

            _logger.LogInformation("Withdraw finished {userId} {newBalance}", request.UserId, newBalance);

            return new NewBalanceDto { UserId = user.Id, NewBalance = newBalance };
        }
    }
}
