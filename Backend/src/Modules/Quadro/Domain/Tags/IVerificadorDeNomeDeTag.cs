namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags;

public interface IVerificadorDeNomeDeTag
{
    bool EstaEmUso(string nome, TagId? excetoTag);
}
