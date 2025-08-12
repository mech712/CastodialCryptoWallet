namespace CastodialCryptoWallet.Api.Middlewares
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidationMiddleware(RequestDelegate next)
        {
            this._next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next.Invoke(context);
            } 
            catch(FluentValidation.ValidationException exception)
            {
                context.Response.StatusCode = 400;
                var message = string.Join(string.Empty, exception.Errors.Select(e => e.ErrorMessage));
                await context.Response.WriteAsJsonAsync(new { ValidationErrors = message });
            }
        }
    }
}
