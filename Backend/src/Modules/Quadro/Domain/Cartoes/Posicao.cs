using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

public sealed record Posicao : ValueObject
{
    public const int TamanhoMaximo = 50;

    private const string Digitos = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
    private const char MenorDigito = '0';
    private const char MaiorDigito = 'z';
    private const char MenorPrefixoPositivo = 'a';
    private const char MaiorPrefixoNegativo = 'Z';
    private const string Primeira = "a0";
    private const string InteiroAntesDaPrimeira = "Zz";

    private Posicao(string valor)
    {
        Valor = valor;
    }

    public string Valor { get; }

    public static Posicao Entre(Posicao? anterior, Posicao? proxima)
    {
        CheckRule(new PosicaoAnteriorDeveVirAntesDaProximaRule(anterior, proxima));

        var valor = ValorEntre(anterior?.Valor, proxima?.Valor);
        CheckRule(new PosicaoDeveCaberEntreAsVizinhasRule(valor));

        return new Posicao(valor);
    }

    public static bool HaEspacoEntre(Posicao? anterior, Posicao? proxima)
    {
        CheckRule(new PosicaoAnteriorDeveVirAntesDaProximaRule(anterior, proxima));

        return ValorEntre(anterior?.Valor, proxima?.Valor).Length <= TamanhoMaximo;
    }

    public static IReadOnlyList<Posicao> Distribuir(int quantidade)
    {
        var posicoes = new List<Posicao>(quantidade);
        Posicao? ultima = null;

        for (var indice = 0; indice < quantidade; indice++)
        {
            ultima = Entre(ultima, proxima: null);
            posicoes.Add(ultima);
        }

        return posicoes;
    }

    private static string ValorEntre(string? anterior, string? proxima)
    {
        if (anterior is null)
        {
            return proxima is null ? Primeira : ValorAntesDe(proxima);
        }

        var inteiroAnterior = ParteInteira(anterior);
        var fracaoAnterior = anterior[inteiroAnterior.Length..];

        if (proxima is not null && ParteInteira(proxima) == inteiroAnterior)
        {
            return inteiroAnterior + FracaoEntre(fracaoAnterior, proxima[inteiroAnterior.Length..]);
        }

        var inteiroSeguinte = InteiroSeguinte(inteiroAnterior);

        return proxima is null || string.CompareOrdinal(inteiroSeguinte, proxima) < 0
            ? inteiroSeguinte
            : inteiroAnterior + FracaoEntre(fracaoAnterior, proxima: null);
    }

    private static string ValorAntesDe(string proxima)
    {
        var inteiro = ParteInteira(proxima);

        return inteiro.Length < proxima.Length ? inteiro : InteiroAnterior(inteiro);
    }

    private static string ParteInteira(string valor)
    {
        var prefixo = valor[0];
        var quantidadeDeDigitos = prefixo >= MenorPrefixoPositivo
            ? prefixo - MenorPrefixoPositivo + 1
            : MaiorPrefixoNegativo - prefixo + 1;

        return valor[..(quantidadeDeDigitos + 1)];
    }

    private static string InteiroSeguinte(string inteiro)
    {
        var digitos = inteiro[1..].TrimEnd(MaiorDigito);
        var digitosQueViram = inteiro.Length - 1 - digitos.Length;

        if (digitos.Length > 0)
        {
            return inteiro[0] + digitos[..^1] + DigitoVizinho(digitos[^1], 1) + new string(MenorDigito, digitosQueViram);
        }

        if (inteiro[0] == MaiorPrefixoNegativo)
        {
            return Primeira;
        }

        var prefixo = (char)(inteiro[0] + 1);
        var quantidadeDeDigitos = prefixo > MenorPrefixoPositivo ? digitosQueViram + 1 : digitosQueViram - 1;

        return prefixo + new string(MenorDigito, quantidadeDeDigitos);
    }

    private static string InteiroAnterior(string inteiro)
    {
        var digitos = inteiro[1..].TrimEnd(MenorDigito);
        var digitosQueViram = inteiro.Length - 1 - digitos.Length;

        if (digitos.Length > 0)
        {
            return inteiro[0] + digitos[..^1] + DigitoVizinho(digitos[^1], -1) + new string(MaiorDigito, digitosQueViram);
        }

        if (inteiro[0] == MenorPrefixoPositivo)
        {
            return InteiroAntesDaPrimeira;
        }

        var prefixo = (char)(inteiro[0] - 1);
        var quantidadeDeDigitos = prefixo < MaiorPrefixoNegativo ? digitosQueViram + 1 : digitosQueViram - 1;

        return prefixo + new string(MaiorDigito, quantidadeDeDigitos);
    }

    private static char DigitoVizinho(char digito, int passo) => Digitos[Digitos.IndexOf(digito) + passo];

    private static string FracaoEntre(string anterior, string? proxima)
    {
        if (proxima is not null)
        {
            var emComum = TamanhoDoComecoEmComum(anterior, proxima);
            if (emComum > 0)
            {
                return proxima[..emComum] + FracaoEntre(anterior[Math.Min(emComum, anterior.Length)..], proxima[emComum..]);
            }
        }

        var digitoAnterior = anterior.Length > 0 ? Digitos.IndexOf(anterior[0]) : 0;
        var digitoDaProxima = proxima is null ? Digitos.Length : Digitos.IndexOf(proxima[0]);

        if (digitoDaProxima - digitoAnterior > 1)
        {
            return Digitos[(digitoAnterior + digitoDaProxima + 1) / 2].ToString();
        }

        if (proxima?.Length > 1)
        {
            return proxima[..1];
        }

        return Digitos[digitoAnterior] + FracaoEntre(anterior.Length > 0 ? anterior[1..] : anterior, proxima: null);
    }

    private static int TamanhoDoComecoEmComum(string anterior, string proxima)
    {
        var tamanho = 0;
        while (tamanho < proxima.Length
            && (tamanho < anterior.Length ? anterior[tamanho] : MenorDigito) == proxima[tamanho])
        {
            tamanho++;
        }

        return tamanho;
    }
}
