# kanban-study (Frontend)

Interface do Nerdojo: React 19 + Vite + TypeScript (strict), SPA. O backend decide; aqui só se mostra e se chama a API.

Os comandos rodam dentro de `Frontend/`. Fontes da verdade, nesta ordem:

1. [`design/Nerdojo-especificacao-frontend.md`](design/Nerdojo-especificacao-frontend.md): valores, textos, regras e contrato da API.
2. `design/Nerdojo.html` e `design/telas/`: aparência (referência estática). Se divergir da especificação, vale a especificação.

Não invente tela, texto, cor ou comportamento.

## Regras inegociáveis

- **Sem regra de negócio no front.** O zod só antecipa os erros com os mesmos limites do backend, que valida tudo de novo.
- **Linguagem:** domínio em português sem acento (`Cartao`, `useSessao`, `FormularioDeEntrada`); interface genérica e termos técnicos em inglês (`components/ui`, `Kbd`, `variant`). Todo texto visível em pt-BR.
- **Sem comentários no código.** A regra `projeto/sem-comentarios` do ESLint falha o lint, e `eslint-disable` não tem efeito (`noInlineConfig`).
- **Sem testes automatizados.** A garantia é `tsc`, lint e a revisão de segurança no fim de cada fase.
- **Sem cor fora dos tokens.** Cores, sombras e raios vêm de `src/index.css`. As únicas cores na tela são as das tags e o vermelho de erro.
- **Sem duração nem curva fora dos tokens** (seção 3.6 da especificação): `duration-*` e `ease-*` com os nomes dos tokens no CSS, `animar` de `lib/movimento.ts` no JavaScript. `prefers-reduced-motion` é tratado só em `src/index.css`.
- **Dependência nova** só com motivo: pacote mantido por mais de uma pessoa ou amplamente usado, e ativo.

## Segurança

- A sessão é um cookie httpOnly. O código nunca lê, guarda nem envia token de sessão, e nunca envia id de conta ou de tenant.
- Nada da conta nem do quadro em `localStorage` ou `sessionStorage`. Só preferências do aparelho, como o tema.
- HTML bruto (`dangerouslySetInnerHTML`, `innerHTML`) é proibido pelo lint: título, descrição e nome de tag são texto de pessoas.
- `conta` e `token` dos links de e-mail são lidos do `#`, ficam só em memória e saem da barra de endereço ao abrir (`lib/linkDoEmail.ts`). Abrir o link não chama a API.
- `?voltar=` só aceita `/` e `/cartoes/<id>`, com a query (`lib/rotas.ts`); qualquer outro valor leva para `/`. Nenhum outro destino de navegação vem da URL.
- Mensagens de acesso são genéricas: a interface nunca diz se um e-mail tem conta.
- Ao sair, perder a sessão ou mudar de conta, a página recarrega (`api/sessao.ts`). A partir daí nenhuma chamada sai da página antiga (`abandonarPagina`). Isso derruba cache, fila de alterações, esperas e respostas em voo da conta anterior. As outras abas são avisadas por `BroadcastChannel`, sem dado da conta na mensagem.
- Tudo que começa com `VITE_` é público. `APP_URL_PUBLICA` também entra no HTML no build (Open Graph), então mudar o endereço exige gerar a imagem do `web` de novo.

## Pastas

```
src/api/             cliente.ts (fetch, ProblemDetails, Retry-After), sessao.ts (QueryClient e sessão), um arquivo por recurso
src/components/ui/   shadcn ajustado aos tokens; sem domínio
src/components/      uma pasta por assunto: marca, conta, quadro, filtro, cartao, tags
src/hooks, src/lib   hooks e funções sem interface
src/routes/          uma tela por arquivo, mais as guardas de rota
public/tema.js       aplica o tema antes da primeira pintura
scripts/gravar-demo/ roteiro que grava as animações do README; fora do build, não é teste
```

## API

- Sempre por `api/cliente.ts`, com caminho relativo (`/api/v1/...`). Em desenvolvimento o proxy do Vite leva para `http://localhost:5080`.
- Erro vira `ErroDaApi`. `400` com `errors` vai para baixo do campo (`mostrarErrosNosCampos`); o resto vira mensagem por `mensagemDaFalha`.
- `401` em qualquer chamada encerra a sessão local, e a guarda de rota leva para `/entrar`.
- Os caches `['quadro']` e `['tags']` guardam só o que o servidor confirmou.
- Toda alteração do quadro é uma `Alteracao` enviada por `useAlterar` (`api/alteracoes.ts`): o que enviar, como aplicar na tela e o aviso da falha. A tela é o cache mais as alterações pendentes, em ordem, então uma falha se desfaz sozinha. `aplicar` precisa poder rodar duas vezes sem mudar o resultado.
- Elas vão uma por vez. `429` espera o `Retry-After` e tenta mais uma vez; sem internet, a fila espera a conexão voltar.
- Item criado ganha um id provisório, estável na tela; a troca pelo id real só acontece ao montar a chamada ou a URL (`api/identidades.ts`).
- O cartão aberto vem da URL (`/cartoes/:id`, `hooks/useCartaoAberto.ts`), nunca de um estado à parte.
- Ao mover, a API recebe a coluna e os vizinhos do cartão, nunca a posição: quem calcula é o backend.

## Comandos

```bash
npm ci
npm run dev       # http://localhost:5173; precisa da API no ar (docker compose up -d na raiz)
npm run lint      # ESLint sem avisos + Prettier
npm run build     # tsc + Vite
npm run format
npm run gravar-demo   # grava as animações do README em design/animacoes; precisa da API e do Mailpit no ar, do Chrome e do ffmpeg com WebP
```

## Definição de pronto

`npm run lint` e `npm run build` verdes, a tela comparada com o protótipo nos dois temas e no celular, o fluxo exercitado contra a API real e o `security-reviewer` sem bloqueantes no fim da fase.
