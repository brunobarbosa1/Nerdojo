namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

internal static class EmailsDaConta
{
    public static EmailDaConta Confirmacao(string destinatario, string link) =>
        new(
            destinatario,
            "Confirme seu e-mail no Nerdojo",
            $"""
            Olá!

            Para confirmar seu e-mail, abra o link e digite a senha que você criou no cadastro:

            {link}

            O link vale por 24 horas e só funciona uma vez.

            Se você não criou uma conta no Nerdojo, ignore esta mensagem.
            """);

    public static EmailDaConta Redefinicao(string destinatario, string link) =>
        new(
            destinatario,
            "Crie uma nova senha no Nerdojo",
            $"""
            Olá!

            Recebemos um pedido para criar uma nova senha para a sua conta. Abra o link:

            {link}

            O link vale por 1 hora e só funciona uma vez. Ao salvar a nova senha, você sai de todos os aparelhos.

            Se não foi você, ignore esta mensagem. Sua senha continua a mesma.
            """);

    public static EmailDaConta TentativaDeCadastro(string destinatario, string linkDeEsqueciASenha) =>
        new(
            destinatario,
            "Tentativa de cadastro no Nerdojo",
            $"""
            Olá!

            Alguém tentou criar uma conta no Nerdojo com este e-mail, mas ele já tem uma conta.

            Se foi você e não lembra a senha, ou nunca confirmou o e-mail, crie uma nova senha:

            {linkDeEsqueciASenha}

            Se não foi você, ignore esta mensagem. Nada mudou na sua conta.
            """);
}
