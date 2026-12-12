# 0043. Cifrar as chaves dos links de e-mail com um certificado fora do banco e fixar o custo do hash da senha

Data: 2026-12-12

## Status

Aceito

## Contexto

Uma auditoria do caminho da senha e dos tokens pediu duas mudanças na credencial. As chaves do Data Protection, que protegem os links de confirmação e de redefinição ([ADR 0041](0041-transactional-email-and-account-recovery.md)), ficam no PostgreSQL, e uma cópia do banco não pode bastar para criar um link. E o custo do hash da senha era o padrão do Identity, sem decisão registrada.

## Opções consideradas

**Como proteger as chaves:**

1. **Certificado na configuração (`ProtectKeysWithCertificate`).** Prós: é o recurso do próprio framework, sem criptografia nossa. Contras: mais um segredo para gerar e guardar.
2. **`IXmlEncryptor` próprio com uma chave simétrica.** Prós: o segredo é curto. Contras: código de criptografia nosso para manter.
3. **Chaves num volume, fora do banco.** Contras: continuam em claro no disco, e o contêiner passa a ter estado.

**Custo do hash:** o padrão do Identity (100.000 iterações) ou o que a OWASP recomenda para PBKDF2-HMAC-SHA512 (220.000).

## Decisão

Opção 1, e 220.000 iterações.

**Chaves dos links:**

- `App:CertificadoDasChaves` traz o certificado e a chave privada RSA, em PEM, codificados em Base64 para caber numa linha do `.env`. O comando que gera está no `.env.example`.
- É obrigatório fora de Development, com RSA de 2048 bits ou mais. Se a variável não existe no `.env`, o Docker Compose para antes de mexer nos contêineres, e a versão que está no ar continua. Se ela existe mas está vazia, o `acesso` falha; com um valor inválido, a API não sobe.
- Com certificado, a API ignora qualquer chave sem cifra que esteja na tabela (`ChavesCifradas`). A garantia não depende da ordem em que versões e migrações rodaram. Links feitos com uma chave ignorada deixam de valer: quem precisar pede outro.
- O vencimento do certificado não tem efeito: ele só cifra as chaves.

**Hash da senha:**

- O hash antigo é refeito no login, quando a senha está certa. Isso é feito pelo `ServicoDeCredenciais`, e não pelo `CheckPasswordAsync`, que também trocaria o security stamp e derrubaria as outras sessões da conta.
- O tempo da recusa é igual em todos os casos, no login e na confirmação de e-mail: e-mail sem conta calcula um hash com o mesmo hasher, e senha errada contra um hash antigo completa as iterações que faltam.

**Log do banco:** o PostgreSQL roda com `log_error_verbosity=terse`, para o detalhe de um erro de restrição não levar os valores da linha para o log.

## Consequências

- Perder ou trocar o certificado só invalida os links de e-mail pendentes: a API cria uma chave nova. Senhas e sessões não dependem dele. Ao trocar, apague as linhas de `contas.chaves_de_protecao`: as antigas não podem mais ser lidas e só encheriam o log de erros.
- O certificado fica guardado longe dos backups do banco; juntos, os dois voltam a bastar para criar um link.
- Cada login, cadastro e troca de senha custa cerca do dobro de CPU. Os limites por IP e por conta seguram a rajada.
- `HashDaSenhaTests`, `ChavesDosLinksTests` e `deploy/ensaio.sh` conferem o custo, a cifra, a corrida entre o login e a troca de senha, e o log.
