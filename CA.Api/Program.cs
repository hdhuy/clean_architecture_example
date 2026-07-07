using CA.Api.Extensions;
using CA.Application.Common;
using CA.Infrastructure.Common;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration);

var app = builder.Build();

app.UseDevelopmentSwagger();
app.UsePresentation();
app.MapApiEndpoints();

app.Run();
