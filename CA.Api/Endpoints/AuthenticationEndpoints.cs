using CA.Api.Extensions;
using CA.Application.Features.Authentication.Login;
using CA.Application.Features.Authentication.RefreshToken;
using CA.Application.Features.Authentication.Register;
using CA.Application.Features.Authentication.VerifyEmail;
using CA.Application.Abstractions.Messaging;

namespace CA.Api.Endpoints;

public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder MapAuthenticationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/login", LoginAsync)
            .AllowAnonymous()
            .WithName("Login");

        group.MapPost("/register", RegisterAsync)
            .AllowAnonymous()
            .WithName("Register");

        group.MapPost("/verify-email", VerifyEmailAsync)
            .AllowAnonymous()
            .WithName("VerifyEmail");

        group.MapPost("/refresh-token", RefreshTokenAsync)
            .AllowAnonymous()
            .WithName("RefreshToken");

        return app;
    }

    private static async Task<IResult> LoginAsync(LoginRequest request, ICommandDispatcher commandDispatcher, HttpContext httpContext, CancellationToken cancellationToken)
    {
        var command = new LoginCommand(
            request.Email,
            request.Password,
            httpContext.Connection.RemoteIpAddress?.ToString(),
            httpContext.Request.Headers.UserAgent.ToString());

        var result = await commandDispatcher.Send(command, cancellationToken).ConfigureAwait(false);
        return result.ToHttpResult(httpContext);
    }

    private static async Task<IResult> RegisterAsync(RegisterRequest request, ICommandDispatcher commandDispatcher, HttpContext httpContext, CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(
            request.Email,
            request.DisplayName,
            request.Password);

        var result = await commandDispatcher.Send(command, cancellationToken).ConfigureAwait(false);
        return result.ToHttpResult(httpContext);
    }

    private static async Task<IResult> VerifyEmailAsync(VerifyEmailRequest request, ICommandDispatcher commandDispatcher, HttpContext httpContext, CancellationToken cancellationToken)
    {
        var command = new VerifyEmailCommand(request.Token);

        var result = await commandDispatcher.Send(command, cancellationToken).ConfigureAwait(false);
        return result.ToHttpResult(httpContext);
    }

    private static async Task<IResult> RefreshTokenAsync(RefreshTokenRequest request, ICommandDispatcher commandDispatcher, HttpContext httpContext, CancellationToken cancellationToken)
    {
        var command = new RefreshTokenCommand(
            request.RefreshToken,
            httpContext.Connection.RemoteIpAddress?.ToString(),
            httpContext.Request.Headers.UserAgent.ToString());

        var result = await commandDispatcher.Send(command, cancellationToken).ConfigureAwait(false);
        return result.ToHttpResult(httpContext);
    }

    public sealed record LoginRequest(string Email, string Password);

    public sealed record RegisterRequest(string Email, string DisplayName, string Password);

    public sealed record VerifyEmailRequest(string Token);

    public sealed record RefreshTokenRequest(string RefreshToken);
}
