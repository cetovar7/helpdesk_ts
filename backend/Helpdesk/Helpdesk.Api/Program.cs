using Helpdesk.Api.App_Start;
using Helpdesk.Api.Authentication;
using Helpdesk.Api.Extensions;
using Helpdesk.Api.Swagger;
using Helpdesk.Application;
using Helpdesk.Application.Interfaz.Services;
using Helpdesk.Application.Settings;
using Helpdesk.Infrastructure;
using NLog;
using NLog.Web;

var logger = LogManager.Setup().LoadConfigurationFromAppSettings().GetCurrentClassLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Logging de advertencias y errores en archivo con NLog (configuración en la sección "NLog" de appsettings.json).
    builder.Host.UseNLog();

    // Errores fuera del pipeline HTTP que de otra forma se perderían.
    AppDomain.CurrentDomain.UnhandledException += (sender, eventArgs) =>
        logger.Error(eventArgs.ExceptionObject as Exception, "Excepción no manejada en el dominio de aplicación. Terminando: {IsTerminating}", eventArgs.IsTerminating);

    TaskScheduler.UnobservedTaskException += (sender, eventArgs) =>
    {
        logger.Error(eventArgs.Exception, "Excepción no observada en una tarea asíncrona.");
        eventArgs.SetObserved();
    };

    // 
    Configcs config = new Configcs(builder);

    var connectionString = config.GetConnectionString();
    // Add services to the container.

    // Se añade la inyección de dependencias de la capa de aplicación
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(connectionString);


    // Autenticación JWT (Bearer) y autorización: toda la API requiere un usuario identificado.
    var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>() ?? new JwtSettings();
    jwtSettings.Validate();
    builder.Services.AddSingleton(jwtSettings);
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
    builder.Services.AddJwtAuthentication(jwtSettings);



    // Controllers + manejo global de errores (middleware y filtro de validación)
    builder.Services.AddErrorHandling();
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();


    builder.Services.AddSwaggerDocumentation();

    var CorsPolicyName = "Frontend";
    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
    if (allowedOrigins == null)
    {
        allowedOrigins = new string[0];
    }

    builder.Services.AddCors(options =>
    {
        options.AddPolicy(CorsPolicyName, policy =>
        {
            policy.WithOrigins(allowedOrigins)
                .WithHeaders("Content-Type", "Authorization")
                .WithMethods("GET", "POST", "PUT", "PATCH");
        });
    });


    var app = builder.Build();

    await config.DataDb(app);

    app.UseErrorHandling();


    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    app.UseCors(CorsPolicyName);

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}

catch (Exception ex) when (ex is not HostAbortedException)
{
    // Manejo de excepciones críticas y/o silenciosas
    logger.Fatal(ex, "La aplicación terminó debido a una excepción crítica.");
    throw;
}
finally
{
    // Asegurarse de que NLog cierre correctamente
    LogManager.Shutdown();
}

public partial class Program;
