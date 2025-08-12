namespace CastodialCryptoWallet.Api.Middlewares
{
    public class ExceptionMiddlaware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddlaware> _logger;

        public ExceptionMiddlaware(RequestDelegate next, ILogger<ExceptionMiddlaware> logger)
        {
            this._next = next;
            this._logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
            }
            catch (Exception exception)
            {
                this._logger.LogError(exception, exception.Message);
                context.Response.StatusCode = 500;
                await context.Response.WriteAsJsonAsync(new { Error = "Internal Server Error" });
            }
        }
    }
}
