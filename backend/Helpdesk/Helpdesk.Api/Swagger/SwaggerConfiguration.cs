using System.Reflection;
using Microsoft.OpenApi.Models;

namespace Helpdesk.Api.Swagger
{
    public static class SwaggerConfiguration
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Helpdesk API",
                    Version = "v1",
                    Description = "API REST para administrar tickets de soporte."
                });
            

                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Token obtenido en POST /api/auth/login. Pegar solo el token, sin la palabra Bearer.",
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                };

                options.AddSecurityDefinition("Bearer", securityScheme);
                options.AddSecurityRequirement(new OpenApiSecurityRequirement { [securityScheme] = [] });

                IncludeXmlComments(options, Assembly.GetExecutingAssembly());
                IncludeXmlComments(options, typeof(Application.DependencyInjection).Assembly);
            });

            return services;
        }

        private static void IncludeXmlComments(Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions options, Assembly assembly)
        {
            var path = Path.Combine(AppContext.BaseDirectory, $"{assembly.GetName().Name}.xml");
            if (File.Exists(path))
            {
                options.IncludeXmlComments(path);
            }
        }

    }
}
