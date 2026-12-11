namespace Helpdesk.Application.Settings;

/// <summary>Configuración del token JWT (sección "Jwt" de appsettings).</summary>
public class JwtSettings
{
    public const string SectionName = "Jwt";
    public const int MinSecretKeyLength = 32;

    public string SecretKey { get; init; } = string.Empty;

    public string Issuer { get; init; } = string.Empty;

    public string Audience { get; init; } = string.Empty;

    public int ExpireMinutes { get; init; } = 60;


    public void Validate()
    {
        if (SecretKey.Length < MinSecretKeyLength)
            throw new InvalidOperationException($"Jwt:SecretKey es obligatoria y debe tener al menos {MinSecretKeyLength} caracteres.");

        if (string.IsNullOrWhiteSpace(Issuer) || string.IsNullOrWhiteSpace(Audience))
            throw new InvalidOperationException("Jwt:Issuer y Jwt:Audience son obligatorios.");

        if (ExpireMinutes <= 0)
            throw new InvalidOperationException("Jwt:ExpireMinutes debe ser mayor que cero.");
    }
}
