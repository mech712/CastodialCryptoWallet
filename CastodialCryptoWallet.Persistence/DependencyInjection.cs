using CastodialCryptoWallet.Application.Interfaces;
using CastodialCryptoWallet.Persistence.Contexts;
using CastodialCryptoWallet.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CastodialCryptoWallet.Application
{
    public static class DependencyInjection
    {
        public static void AddPersistenceServices(this IHostApplicationBuilder builder)
        {
            var connectionString = builder.Configuration.GetConnectionString("CastodialCryptoWalletDb");
            
            builder.Services.AddDbContext<ApplicationContext>((sp, options) =>
            {
                options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
                options.UseNpgsql(connectionString, npgsqlOptions =>
                {
                    //npgsqlOptions.UseDateTimeOffsetTranslations();
                });
            });

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
    }
}
