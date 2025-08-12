using CastodialCryptoWallet.Application.Interfaces;
using CastodialCryptoWallet.Domain.Entities;
using CastodialCryptoWallet.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Persistence.Repositories
{
    internal class UserRepository : IUserRepository
    {
        protected ApplicationContext _context;

        public UserRepository(ApplicationContext context)
        {
            this._context = context;
        }

        public async Task<User> CreateUserAsync(string email)
        {
            var user = new User() { Id = Guid.NewGuid(), Email = email, Balance = 0};
            await this._context.Users.AddAsync(user);
            await this._context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetUserByGuidAsync(Guid id)
        {
            return await this._context.Users.Where(u => u.Id == id).SingleOrDefaultAsync();
        }

        public async Task UpdateBalanceAsync(Guid id, decimal amount)
        {
            await this._context.Users
                .Where(u => u.Id == id)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.Balance, u => u.Balance + amount));
        }
    }
}
