using CastodialCryptoWallet.Application.Interfaces;
using CastodialCryptoWallet.Domain.Entities;
using CastodialCryptoWallet.Domain.Enums;
using CastodialCryptoWallet.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Persistence.Repositories
{
    internal class TransactionRepository : ITransactionRepository
    {
        private readonly ApplicationContext _context;

        public TransactionRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task CreateTransaction(User user, TransactionType type, decimal amount)
        {
            var transaction = new Transaction() { Id = Guid.NewGuid(), UserId = user.Id, Type = type, Amount = amount, Dt = DateTimeOffset.Now };
            await this._context.Transactions.AddAsync(transaction);
            await this._context.SaveChangesAsync();
        }
    }
}
