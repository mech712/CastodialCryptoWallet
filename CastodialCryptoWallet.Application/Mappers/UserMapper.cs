using AutoMapper;
using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CastodialCryptoWallet.Application.Mappers
{
    internal class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<User, CreateUserDto>().ForMember(dest => dest.UserId,opt => opt.MapFrom(src => src.Id));
            CreateMap<User, GetBalanceDto>().ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
