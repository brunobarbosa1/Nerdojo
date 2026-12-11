namespace Service.Kanban.Study.API.Configuration.Authentication;

internal sealed class AccessTokenOptions
{
    public const string SectionName = "Authentication:Jwt";

    public const int MinimumSigningKeyBytes = 32;

    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(12);

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SigningKey { get; set; } = string.Empty;

    public byte[] SigningKeyBytes => Convert.FromBase64String(SigningKey);

    public bool IsValid =>
        !string.IsNullOrWhiteSpace(Issuer)
        && !string.IsNullOrWhiteSpace(Audience)
        && DecodedSigningKeyLength() >= MinimumSigningKeyBytes;

    private int DecodedSigningKeyLength()
    {
        if (SigningKey.Any(char.IsWhiteSpace))
        {
            return 0;
        }

        var buffer = new byte[SigningKey.Length];
        return Convert.TryFromBase64String(SigningKey, buffer, out var length) ? length : 0;
    }
}
