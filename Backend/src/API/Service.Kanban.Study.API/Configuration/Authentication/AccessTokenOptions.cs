using System.Text;

namespace Service.Kanban.Study.API.Configuration.Authentication;

internal sealed class AccessTokenOptions
{
    public const string SectionName = "Authentication:Jwt";

    public const int MinimumSigningKeyBytes = 32;

    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(12);

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SigningKey { get; set; } = string.Empty;

    public byte[] SigningKeyBytes => Encoding.UTF8.GetBytes(SigningKey);

    public bool IsValid =>
        !string.IsNullOrWhiteSpace(Issuer)
        && !string.IsNullOrWhiteSpace(Audience)
        && SigningKeyBytes.Length >= MinimumSigningKeyBytes;
}
