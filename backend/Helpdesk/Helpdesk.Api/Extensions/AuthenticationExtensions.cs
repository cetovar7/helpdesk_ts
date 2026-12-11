using System.Text;
using Helpdesk.Application.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Helpdesk.Api.Extensions;

/// <summary>Autenticación JWT (Bearer) y política de autorización global.</summary>
public static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, JwtSettings settings)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                // Respuesta 401 en formato ProblemDetails, igual que el resto de errores de la API.
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();

                        var logger = context.HttpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(AuthenticationExtensions).FullName!);
                        
                        logger.LogWarning($"Petición rechazada con 401 en {context.Request.Method} {context.Request.Path}: {context.AuthenticateFailure?.Message ?? "No Autenticado"}");
                        
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                        var problemDetails = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                        await problemDetails.WriteAsync(new ProblemDetailsContext
                        {
                            HttpContext = context.HttpContext,
                            ProblemDetails = new ProblemDetails
                            {
                                Status = StatusCodes.Status401Unauthorized,
                                Title = "No autenticado",
                                Detail = "Envía el header Authorization: Bearer {token}. Obtén el token en POST /api/auth/login."
                            }
                        });
                    }
                };
            });

        // Toda la API requiere un usuario autenticado, salvo los endpoints marcados con [AllowAnonymous].
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }
}
