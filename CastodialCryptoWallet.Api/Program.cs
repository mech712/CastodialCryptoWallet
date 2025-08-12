
using CastodialCryptoWallet.Api.Apis;
using CastodialCryptoWallet.Api.Middlewares;
using CastodialCryptoWallet.Application;
using CastodialCryptoWallet.Persistence.Contexts;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace CastodialCryptoWallet.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.AddPersistenceServices();
            builder.AddApplicationServices();

            builder.Services.AddProblemDetails();

            builder.Services.AddValidatorsFromAssemblyContaining<Program>();


            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
                await db.Database.MigrateAsync();
            }

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseMiddleware<ValidationMiddleware>();
            app.UseMiddleware<ExceptionMiddlaware>();

            app.MapEndpoints();

            app.Run();
        }
    }
}
