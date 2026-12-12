# 0042. Produção com Nginx na borda e usuário do banco com menos privilégios

Data: 2026-12-12

## Status

Aceito

## Contexto

A fase F3 fecha o que o [ADR 0040](0040-resource-limits-reverse-proxy-and-containers.md) deixou para o deploy: o Nginx que serve o front e passa `/api` para a API, o TLS, o endereço confiável para `X-Forwarded-For` e um usuário do banco que não seja o dono das tabelas. O repositório é público, então nenhum valor de produção pode aparecer.

## Opções consideradas

**TLS**

1. Certificado do host montado no contêiner. Contras: a chave é legível só pelo root do host e cada VPS fica de um jeito.
2. Certbot em contêiner, com os certificados num volume. Prós: só depende do Docker; a mesma receita em qualquer máquina. Contras: a renovação é um agendamento do host.

**Usuário do banco**

1. A API usa o superusuário do contêiner. Contras: uma falha de SQL injection viraria execução de comando no servidor do banco.
2. A API usa um usuário que só lê e grava linhas, e as migrações rodam antes, num contêiner próprio, com o dono das tabelas.

## Decisão

Opção 2 nas duas.

**Borda (`web`):**

- O domínio sai de `APP_URL_PUBLICA`. Pedido para outro domínio tem o handshake recusado, e HTTP só redireciona ou responde ao desafio do certificado.
- Cabeçalhos em toda resposta: HSTS de um ano (sem `includeSubDomains`, para não decidir por outros subdomínios), `nosniff` e `Referrer-Policy: no-referrer`.
- CSP do front: `default-src 'none'`, scripts só do próprio site e sem `eval`. `style-src-elem` aceita `'unsafe-inline'` porque o sonner, o vaul e a trava de rolagem do Radix criam `<style>` em tempo de execução; atributos `style` seguem bloqueados. Trusted Types fica de fora: quebra essas bibliotecas.
- `index.html` sai com `no-cache` e os arquivos com hash com cache de um ano. Arquivo de versão antiga responde 404, nunca o `index.html`.
- Respostas da API saem com `no-store` e CSP `default-src 'none'`, sem compressão.
- No máximo 64 pedidos ao mesmo tempo por IP. O Nginx recebe a resposta inteira da API antes de repassar, em disco quando ela é grande, e assim um leitor lento não segura a vaga de leitura do ADR 0040.
- O `access_log` não grava a query string, e o log de erros só registra do nível `error` para cima.
- As portas só são publicadas em IPv4: em IPv6, o proxy de portas do Docker trocaria o endereço de quem acessa pelo da rede interna, e todos dividiriam o mesmo limite por IP.

**Redes:** `borda` (Nginx e API) com endereço fixo para o Nginx, o único em `ReverseProxy:TrustedAddresses`; `dados` (banco, migração e API) sem saída para fora. `REDE_DO_SITE` troca a faixa se ela colidir com outra rede da máquina.

**Banco:** a cada subida, `migracao` roda `migrate` com o dono das tabelas e termina; depois `acesso` roda `deploy/acesso-da-api.sh`, que cria ou atualiza o usuário `nerdojo_api` e dá a ele leitura e escrita nas linhas de todos os schemas de módulo. Só então a API sobe. Como roda sempre, uma migração nova não precisa de `GRANT`, trocar a senha é só mudar o `.env` e subir, e um volume antigo não pede passo à mão. Sem `POSTGRES_API_PASSWORD`, o `acesso` falha e a API não sobe.

**Ensaio:** `deploy/ensaio.sh` sobe a composição de produção num projeto separado, com certificado descartável, e confere cabeçalhos, recusas, portas, limite por IP, gravação pela API e privilégios do usuário do banco. O CI roda o mesmo script.

## Consequências

- O domínio não pode ter registro `AAAA` apontando para o servidor.
- Na máquina de quem desenvolve, a API continua com o dono do banco e o Nginx não sobe.
- A renovação do certificado depende de um agendamento no host (README da raiz).
