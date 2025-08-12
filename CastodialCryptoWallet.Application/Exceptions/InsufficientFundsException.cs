using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.Exceptions
{
    public class InsufficientFundsException : ApplicationException
    {
        public InsufficientFundsException() : base("Insufficient funds") { }

        public InsufficientFundsException(string? message) : base(message)
        {
        }

        public InsufficientFundsException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
