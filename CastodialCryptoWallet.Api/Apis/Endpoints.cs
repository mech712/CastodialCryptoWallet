using CastodialCryptoWallet.Api.Requests;
using CastodialCryptoWallet.Application.DTOs;
using CastodialCryptoWallet.Application.UseCases.Commands.CreateUser;
using CastodialCryptoWallet.Application.UseCases.Commands.DepositUserBalance;
using CastodialCryptoWallet.Application.UseCases.Commands.WithdrawUserBalance;
using CastodialCryptoWallet.Application.UseCases.Queries.GetUserBalance;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using System.ComponentModel.DataAnnotations;

namespace CastodialCryptoWallet.Api.Apis
{
    public static class Endpoints
    {
        public static IEndpointRouteBuilder MapEndpoints(this IEndpointRouteBuilder app)
        {
            var userApi = app.MapGroup("api/users");

            userApi.MapPost("/", CreateUserAsync);

            userApi.MapGet("/{userId}/balance", GetUserBalanceAsync);

            userApi.MapPost("/{userId}/deposit", DepositUserBalanceAsync);

            userApi.MapPost("/{userId}/withdraw", WithdrawUserBalanceAsync);

            return app;
        }

        private static async Task<Ok<CreateUserDto>> CreateUserAsync(CreateUserCommand cmd, IMediator mediator, IValidator<CreateUserCommand> validator, CancellationToken ct)
        {
            validator.ValidateAndThrow(cmd);

            var user = await mediator.Send(cmd, ct);
            return TypedResults.Ok(user);
        }

        private static async Task<Results<Ok<GetBalanceDto>, NotFound<ErrorDto>>> GetUserBalanceAsync(Guid userId, IMediator mediator, CancellationToken ct)
        {
            var result = await mediator.Send(new GetUserBalanceQuery() { Id = userId }, ct);

            if (result.TryPickT0(out var balance, out var err))
            {
                return TypedResults.Ok(balance);
            }
            else
            {
                return TypedResults.NotFound(new ErrorDto() { Error = err.Message });
            }
        }

        private static async Task<Results<Ok<NewBalanceDto>, NotFound<ErrorDto>>> DepositUserBalanceAsync(Guid userId, AmountRequestModel request, IMediator mediator, IValidator<DepositUserBalanceCommand> validator, CancellationToken ct)
        {
            var cmd = new DepositUserBalanceCommand { UserId = userId, Amount = request.Amount };
            validator.ValidateAndThrow(cmd);

            var result = await mediator.Send(cmd, ct);

            if (result.TryPickT0(out var balance, out var err))
            {
                return TypedResults.Ok(balance);
            }
            else
            {
                return TypedResults.NotFound(new ErrorDto() { Error = err.Message });
            }
        }

        private static async Task<Results<Ok<NewBalanceDto>, NotFound<ErrorDto>, BadRequest<ErrorDto>, BadRequest>> WithdrawUserBalanceAsync(Guid userId, AmountRequestModel request, IMediator mediator, IValidator<WithdrawUserBalanceCommand> validator, CancellationToken ct)
        {
            var cmd = new WithdrawUserBalanceCommand { UserId = userId, Amount = request.Amount };
            validator.ValidateAndThrow(cmd);

            var result = await mediator.Send(cmd, ct);

            if (result.IsT0)
            {
                var balance = result.AsT0;
                return TypedResults.Ok(balance);
            }

            if (result.IsT1)
            {
                var err = result.AsT1;
                return TypedResults.NotFound(new ErrorDto() { Error = err.Message });
            }

            if (result.IsT2)
            {
                var err = result.AsT2;
                return TypedResults.BadRequest(new ErrorDto() { Error = err.Message });
            }

            return TypedResults.BadRequest();
        }
    }
}
