using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.DTOs
{
    public class NewBalanceDto
    {
        public Guid UserId { get; set; }
        public decimal NewBalance { get; set; }
    }
}
