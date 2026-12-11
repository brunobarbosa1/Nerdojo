namespace Service.Kanban.Study.Modules.Contas.Domain.Contas;

public interface IVerificadorDeEmailEmUso
{
    bool EstaEmUso(string emailNormalizado);
}
