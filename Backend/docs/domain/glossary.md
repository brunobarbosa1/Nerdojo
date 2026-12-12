# Glossário (linguagem ubíqua)

Termos da seção 4 do plano. No código, sem acento nem cedilha (ADR 0035).

| Termo | No código | Definição | Módulo |
|---|---|---|---|
| Conta | `Conta`, `ContaId` | Pessoa cadastrada com nome e e-mail. O id da conta é o tenant: cada conta tem o próprio quadro | Contas |
| Cadastrar | `Conta.Cadastrar` | Criar uma conta com nome, e-mail e senha. A conta só entra depois de confirmar o e-mail | Contas |
| Entrar | `EntrarCommand` | Fazer login com e-mail e senha. Erro sempre "E-mail ou senha inválidos", sem dizer se o e-mail existe nem se falta confirmá-lo | Contas |
| Senha | `Senha` | Valor de 8 a 128 caracteres. O domínio só valida o tamanho; a senha não é guardada, só o hash na credencial | Contas |
| Credencial | `Credencial` (infraestrutura) | Hash da senha da conta, guardado pelo ASP.NET Core Identity na tabela `contas.credenciais`, com o mesmo id da conta | Contas |
| Sessão | `SessaoDaContaDto` | Acesso aberto por um login, válido por 12 horas. A versão da sessão muda quando a conta sai, troca ou redefine a senha, e as sessões com a versão antiga são recusadas | Contas |
| Encerrar sessões | `EncerrarSessoesCommand` | Sair: invalida as sessões da conta em todos os aparelhos | Contas |
| Trocar senha | `TrocarSenhaCommand` | Definir uma senha nova estando logado, com a senha atual | Contas |
| Confirmar e-mail | `ConfirmarEmailCommand` | Provar que o e-mail é de quem se cadastrou, com o link recebido e a senha da conta | Contas |
| Redefinir senha | `RedefinirSenhaCommand` | Definir uma senha nova sem saber a atual, com o link de "esqueci a senha". Também confirma o e-mail | Contas |
| Link | `TokenDaContaDto` | Endereço enviado por e-mail com um token de uso único: 24 horas para confirmar, 1 hora para redefinir | Contas |
| Tentativa de cadastro | `AvisarTentativaDeCadastroCommand` | Cadastro com um e-mail que já tem conta. Quem tentou não fica sabendo; o dono recebe um aviso | Contas |
| Quadro | módulo `Quadro` | O kanban de estudos de uma conta, com as três colunas fixas | Quadro |
| Cartão | `Cartao`, `CartaoId` | Algo que a pessoa quer estudar: título (1 a 100 caracteres), descrição opcional (até 2000, com quebras de linha), coluna, posição e até 10 tags do próprio quadro, sem repetição. No máximo 1000 por conta | Quadro |
| Criar cartão | `Cartao.Criar` | O cartão entra no fim da coluna escolhida; sem coluna, no fim de Quero aprender (`Cartao.ColunaInicial`) | Quadro |
| Editar cartão | `Cartao.Editar` | Trocar título, descrição e tags de uma vez. Não muda coluna nem posição | Quadro |
| Excluir cartão | `Cartao.Excluir` | Apagar o cartão | Quadro |
| Remover tag | `Cartao.RemoverTag` | Tirar uma tag do cartão. É o que acontece em cada cartão quando a tag é excluída | Quadro |
| Coluna | `Coluna` | Onde o cartão está: Quero aprender (`QueroAprender`), Estudando (`Estudando`) ou Dominei (`Dominei`) | Quadro |
| Posição | `Posicao` | Ordem do cartão dentro da coluna, um texto ordenável de até 50 caracteres (fractional indexing, ADR 0039) | Quadro |
| Rebalancear | `Posicao.Distribuir` | Dar posições novas e curtas a todos os cartões de uma coluna quando não cabe mais uma posição entre dois vizinhos | Quadro |
| Mover | `Cartao.MoverPara` | Levar um cartão para qualquer coluna ou mudar a ordem dentro dela. `antesDe` é o cartão que fica logo abaixo do movido; `depoisDe`, o que fica logo acima. Com os dois, o cartão entra logo depois do `depoisDe`, mesmo que haja outros entre eles (cartões ocultos pelo filtro). Sem nenhum, vai para o fim da coluna. Se já está no lugar pedido, nada acontece | Quadro |
| Filtrar | `ObterQuadroQuery` | Mostrar só os cartões com pelo menos uma das tags escolhidas. As três colunas aparecem sempre | Quadro |
| Tag | `Tag`, `TagId` | Rótulo livre com nome único no quadro (sem diferenciar maiúsculas) e uma cor. No máximo 100 por conta | Quadro |
| Cor | `Cor` | Uma das 8 cores da paleta fixa de tags, guardada pelo nome: `azul`, `verde`, `ambar`, `vermelho`, `violeta`, `rosa`, `ciano`, `laranja`. O front escolhe o tom de cada uma | Quadro |
| Renomear | `Tag.Renomear` | Trocar o nome da tag, mantendo-o único no quadro | Quadro |
| Alterar a cor | `Tag.AlterarCor` | Trocar a cor da tag por outra da paleta | Quadro |
| Excluir tag | `Tag.Excluir` | Apagar a tag. Ela sai de todos os cartões da conta na mesma transação (`TagExcluidaDomainEventHandler`) | Quadro |
