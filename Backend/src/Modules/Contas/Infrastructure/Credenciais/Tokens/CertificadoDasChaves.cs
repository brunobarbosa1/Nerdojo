using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;

public static class CertificadoDasChaves
{
    public const int MenorChave = 2048;

    public static bool TentarLer(string pemEmBase64, [NotNullWhen(true)] out X509Certificate2? certificado)
    {
        certificado = null;
        try
        {
            var pem = Encoding.ASCII.GetString(Convert.FromBase64String(pemEmBase64));
            var lido = X509Certificate2.CreateFromPem(pem, pem);
            using var chavePrivada = lido.GetRSAPrivateKey();
            if (chavePrivada is null or { KeySize: < MenorChave })
            {
                lido.Dispose();
                return false;
            }

            certificado = lido;
            return true;
        }
        catch (Exception exception) when (exception is FormatException or CryptographicException or ArgumentException)
        {
            return false;
        }
    }
}
