using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }

        public required string Email { get; set; }

        public decimal Balance { get; set; }
    }
}
