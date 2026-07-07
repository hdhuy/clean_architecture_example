using CA.Api.Endpoints;

namespace CA.Api.Extensions;

public static class EndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAuthenticationEndpoints();
        return app;
    }
}
