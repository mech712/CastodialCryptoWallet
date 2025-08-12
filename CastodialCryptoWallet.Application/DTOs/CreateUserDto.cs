using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.DTOs
{
    public class CreateUserDto
    {
        public Guid UserId { get; set; }
        public required string Email { get; set; }
        public decimal Balance { get; set; }
    }
}
