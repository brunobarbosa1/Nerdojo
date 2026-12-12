using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.Repositories;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;

internal sealed class ChavesCifradas(IXmlRepository repositorio) : IXmlRepository
{
    private const string ChaveEmClaro = "masterKey";

    public IReadOnlyCollection<XElement> GetAllElements() =>
        [.. repositorio.GetAllElements().Where(chave => !chave.Descendants(ChaveEmClaro).Any())];

    public void StoreElement(XElement element, string friendlyName) => repositorio.StoreElement(element, friendlyName);
}
