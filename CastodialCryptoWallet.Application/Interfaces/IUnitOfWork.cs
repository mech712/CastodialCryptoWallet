using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        Task BeginTransactionAsync(System.Data.IsolationLevel isolationLevel);
        Task CommitAsync();
        Task RollbackAsync();
    }
}
