using Helpdesk.Infrastructure.Percistencia;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.App_Start
{
    public class Configcs
    {
        private readonly WebApplicationBuilder builder;

        public Configcs(WebApplicationBuilder builder)
        {
            this.builder = builder;
        }

        public string GetConnectionString()
        {
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Falta la cadena de conexión ConnectionStrings:DefaultConnection en appsettings.json.");
            }

            return connectionString;
        }

        public async Task DataDb(WebApplication app)
        {
            var mensajeError = $"[ADVERTENCIA] No se pudo conectar a la base de datos Helpdesk. Ejecuta db/01_esquema.sql en SQL Server y revisa ConnectionStrings:DefaultConnection en appsettings.json (nombre de la instancia). ¨{Environment.NewLine}";   

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<HelpdeskDbContext>();

                if (!await db.Database.CanConnectAsync())
                {
                    app.Logger.LogWarning(mensajeError);
                    throw new InvalidOperationException();

                }
            }
        }

    }
}
