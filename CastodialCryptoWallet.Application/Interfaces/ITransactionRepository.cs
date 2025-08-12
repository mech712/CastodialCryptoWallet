using CastodialCryptoWallet.Domain.Entities;
using CastodialCryptoWallet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.Interfaces
{
    public interface ITransactionRepository
    {
        Task CreateTransaction(User user, TransactionType type, decimal amount);
    }
}
