using CA.Application.Abstractions.Authentication;
using CA.Application.Abstractions.Common;
using CA.Application.Abstractions.Data;
using CA.Application.Abstractions.Repositories;
using CA.Application.Features.Authentication.Login;
using CA.Application.Features.Authentication.Register;
using CA.Domain.Interfaces;
using CA.Infrastructure.Identity;
using CA.Infrastructure.Persistence;
using CA.Infrastructure.Persistence.Interceptors;
using CA.Infrastructure.Persistence.Repositories;
using CA.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CA.Infrastructure.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<RefreshTokenOptions>(configuration.GetSection(RefreshTokenOptions.SectionName));
        services.Configure<EmailVerificationOptions>(configuration.GetSection(EmailVerificationOptions.SectionName));
        services.Configure<AuthenticationOptions>(configuration.GetSection(AuthenticationOptions.SectionName));

        services.AddScoped<AuditableEntitySaveChangesInterceptor>();
        services.AddScoped<DomainEventSaveChangesInterceptor>();

        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString("LocalPostgreSqlConnection");

            options.UseNpgsql(connectionString);
            options.AddInterceptors(
                serviceProvider.GetRequiredService<AuditableEntitySaveChangesInterceptor>(),
                serviceProvider.GetRequiredService<DomainEventSaveChangesInterceptor>());
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<ITransactionManager, TransactionManager>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IEmailVerificationTokenRepository, EmailVerificationTokenRepository>();

        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IRefreshTokenService, RefreshTokenService>();
        services.AddSingleton<IEmailVerificationTokenService, EmailVerificationTokenService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<ApplicationDbContextInitializer>();

        return services;
    }
}
