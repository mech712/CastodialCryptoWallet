using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CastodialCryptoWallet.Domain.Entities;

namespace CastodialCryptoWallet.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User> CreateUserAsync(string email);
        Task<User?> GetUserByGuidAsync(Guid id);
        Task UpdateBalanceAsync(Guid id, decimal amount);
    }
}
