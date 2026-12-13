# Nerdojo — especificação de implementação (do zero)

> **Como usar este prompt:** este documento fica em `Frontend/design/` do monorepo `kanban-study`, junto com:
> 1. `Frontend/design/Nerdojo.html`: o design exportado (referência visual de todas as telas, nos dois temas);
> 2. `Frontend/design/nerdojo-marca/`: SVGs do logo, favicon e ícones PNG/ICO.
>
> Ele é lido pelo Claude Code nas fases F1 a F3 do `PLANO-KANBAN-ESTUDOS.md`. O plano e o `CLAUDE.md` da raiz continuam valendo (domínio em português, sem comentários no código, front sem testes). **O backend já existe**: o contrato da seção 9 é o da API real em `Backend/`.
>
> **Regra de ouro:** este documento é a fonte da verdade para valores (cores, tamanhos, textos, regras). O HTML é a fonte da verdade para a **aparência**. Se os dois divergirem, siga este documento e aponte a divergência. Não invente telas, textos, cores ou comportamentos que não estejam aqui; quando algo faltar, pergunte antes de decidir.

---

## 0. Decisões já tomadas

| Decisão | Valor |
|---|---|
| Framework | **React 19 + Vite + TypeScript** (strict), SPA |
| Roteamento | `react-router` (v7, modo biblioteca) |
| Estado de servidor | `@tanstack/react-query` v5 |
| Backend | **API real** em `Backend/` (.NET 10), contrato na seção 9. **Não crie adaptador mock** nem `localStorage` para dados |
| Autenticação | sessão por cookie httpOnly emitido pela API. `fetch` com `credentials: "include"`, sempre para a própria origem |
| Desenvolvimento | proxy do Vite: `/api` → `http://localhost:5080` (mesma origem, o cookie funciona como em produção) |
| Gerenciador de pacotes | `npm` |
| Testes | **nenhum** no front (decisão do projeto). A garantia vem de lint, `tsc` e da revisão de segurança |
| Comentários | **nenhum** no código. ESLint com regra que proíbe comentários (`no-warning-comments` não basta: use `eslint-plugin-no-comments` ou regra equivalente) |

## 1. O produto

**Nerdojo** (nerd + dojo): o dojo onde o grupo treina até dominar cada assunto. Cada pessoa tem a própria conta e o próprio quadro kanban pessoal com o que quer aprender.

**Para quem:** qualquer pessoa que estuda alguma coisa, não só quem programa. "Nerd" aqui é quem gosta de aprender. Um quadro pode ter "Verbos irregulares em inglês", "Acordes com pestana" e "Reserva de emergência" lado a lado com "Docker Compose". Por isso:
- a interface fala em **assuntos**, nunca em "tecnologias", "stack" ou jargão de programação;
- os textos de exemplo, sugestões e prévias **misturam áreas** (idiomas, música, finanças, saúde, concursos, programação), usando o conjunto da seção 4.13;
- se o `Nerdojo.html` mostrar exemplos só de programação, **vale este documento**: troque pelos exemplos da seção 4.13, mantendo layout e cores.

- Quadro com **3 colunas fixas**, nesta ordem e com estes nomes exatos: **"Quero aprender"**, **"Estudando"**, **"Dominei"**.
- Cartão: **título** (obrigatório, 1–100 caracteres), **descrição** opcional (até 2000), **até 10 tags**.
- Arrastar e soltar cartões entre colunas e para reordenar dentro da coluna, **também por teclado**.
- Tags de **assunto** criadas na hora (digitou um nome que não existe → opção "Criar tag"), cada uma com uma das **8 cores** da paleta.
- Filtro do quadro por tags.
- Toda a interface em **português do Brasil**.

---

## 2. Stack e componentes obrigatórios

- **Tailwind CSS** + **shadcn/ui** (instale via CLI). Use estes componentes do shadcn, sem recriar do zero: `Button`, `Card`, `Input`, `Textarea`, `Label`, `Sheet`, `Dialog`, `AlertDialog`, `Popover`, `Command`, `Checkbox`, `Badge`, `Tabs`, `ToggleGroup`, `DropdownMenu`, `Tooltip`, `Skeleton`, `Sonner` (toasts), `Separator`, `ScrollArea`, `Avatar`, `Drawer` (mobile, vaul).
- **Ícones:** `lucide-react`, sempre com `strokeWidth={1.5}` (traço fino). Tamanhos: 14–16 px na interface, 18–20 px no mobile e 24 px no FAB.
- **Fontes:** pacote npm `geist`. Use **Geist** na interface e **Geist Mono** em números, contadores e atalhos de teclado. Pesos usados: 300, 400, 500, 600 (e 700 em nenhum lugar).
- **Arrastar e soltar:** `@dnd-kit/core` + `@dnd-kit/sortable` + `@dnd-kit/utilities`.
- **Tema:** `next-themes` (funciona em Vite) com `attribute="class"`, `defaultTheme="system"`, `enableSystem`.
- **Formulários:** `react-hook-form` + `zod`.

---

## 3. Design tokens

### 3.1 Cores da interface (variáveis CSS do shadcn)

A interface é **monocromática**. As únicas cores na tela vêm das **tags** (e do vermelho de erro ou destrutivo). Não use cinza azulado: o escuro é preto de verdade.

Defina em `src/index.css` como valores hex (ou o equivalente em HSL/OKLCH), mantendo exatamente estes valores:

| Token | Claro | Escuro |
|---|---|---|
| `--background` | `#FAFAF9` | `#0A0A0A` |
| `--foreground` | `#0A0A0A` | `#EDEDED` |
| `--card` / `--popover` | `#FFFFFF` | `#141414` |
| `--card-foreground` / `--popover-foreground` | `#0A0A0A` | `#EDEDED` |
| `--primary` | `#0A0A0A` | `#EDEDED` |
| `--primary-foreground` | `#FAFAF9` | `#0A0A0A` |
| `--secondary` / `--accent` / `--muted` | `#F1F1EF` | `#1C1C1C` |
| `--muted-foreground` | `#6B6B68` | `#9B9B9B` |
| `--border` / `--input` | `#E8E8E5` | `#242424` |
| `--border-strong` (token novo) | `#C9C9C5` | `#3D3D3D` |
| `--progresso-aprender` (linha de progresso) | `#D6D6D2` | `#333333` |
| `--progresso-estudando` (linha de progresso) | `#8A8A86` | `#6B6B6B` |
| `--ring` | `#0A0A0A` | `#EDEDED` |
| `--destructive` | `#DC2626` | `#F87171` |
| `--destructive-foreground` | `#FFFFFF` | `#0A0A0A` |
| Overlay (scrim) de Sheet e Dialog | `rgba(10,10,10,.28)` | `rgba(0,0,0,.60)` |
| Alerta de erro, fundo | `#FEF2F2` | `rgba(248,113,113,.10)` |
| Alerta de erro, borda | `#FCA5A5` | `rgba(248,113,113,.33)` |
| Alerta de erro, texto | `#B91C1C` | `#FCA5A5` |

Registre `border-strong` no `tailwind.config` (`colors.border.strong` ou `borderStrong`).

### 3.2 Paleta das tags (as únicas cores)

São 8 cores. Cada uma tem **ponto** (dot), **texto** e **fundo** (o dot com 12% de opacidade no claro e 14% no escuro). A API guarda e devolve só a **chave** (`azul`, `verde`…), nunca o hex. As chaves abaixo são exatamente as aceitas pelo backend no campo `cor` (sem acento: `ambar`).

| Chave | Nome na UI | Dot claro | Texto claro | Dot escuro | Texto escuro |
|---|---|---|---|---|---|
| `azul` | Azul | `#2563EB` | `#1D4ED8` | `#60A5FA` | `#93C5FD` |
| `verde` | Verde | `#16A34A` | `#15803D` | `#4ADE80` | `#86EFAC` |
| `ambar` | Âmbar | `#D97706` | `#B45309` | `#FBBF24` | `#FCD34D` |
| `vermelho` | Vermelho | `#DC2626` | `#B91C1C` | `#F87171` | `#FCA5A5` |
| `violeta` | Violeta | `#7C3AED` | `#6D28D9` | `#A78BFA` | `#C4B5FD` |
| `rosa` | Rosa | `#DB2777` | `#BE185D` | `#F472B6` | `#F9A8D4` |
| `ciano` | Ciano | `#0891B2` | `#0E7490` | `#22D3EE` | `#67E8F9` |
| `laranja` | Laranja | `#EA580C` | `#C2410C` | `#FB923C` | `#FDBA74` |

Fundo do chip: claro = dot + alfa `1F` (≈12%); escuro = dot + alfa `24` (≈14%). Exemplo: `#2563EB1F`.

Implemente como variáveis CSS `--tag-<chave>-dot`, `--tag-<chave>-text` e `--tag-<chave>-bg`, redefinidas em `.dark`, para o componente `TagChip` não precisar saber o tema.

### 3.3 Tipografia

| Uso | Tamanho / peso / entrelinha / tracking |
|---|---|
| Nome do app no topo | 17 px / 600 / — / −0.035em |
| Título de coluna | 28 px / 300 / 1.1 / −0.04em |
| Contador de coluna | Geist Mono 13 px, `muted-foreground` |
| Título do cartão | 14 px / 500 / 1.4 / −0.01em (em "Dominei": peso **400**) |
| Descrição no cartão | 13 px / 400 / 1.45, `muted-foreground`, **máx. 2 linhas** (`line-clamp-2`) |
| Chip de tag | 12 px / 500, altura 22, padding-x 8, raio 6, ponto de 6 px, gap 6 |
| Botões | 13 px / 500, altura 34 (primário do topo) ou 32 |
| Título "Entrar" / "Criar conta" | 52 px / 300 / 1.05 / −0.055em |
| Headline do painel de login | 84 px / 300 / 1.0 / −0.055em ("Dominei." em 400) |
| `kbd` | Geist Mono 11 px, altura 18, mín. 18 de largura, padding-x 5, borda 1 px (inferior 2 px), raio 4 |

### 3.4 Forma, espaço e profundidade

- Bordas de **1 px**. Raio padrão de **8 px** (cartões, inputs, botões). Popover e dialog: 10–12 px. Chips: 6 px.
- **Quase sem sombra.** A profundidade vem de contraste e camadas. Use sombra só em elementos flutuantes:
  - Popover, Toast: `0 16px 40px -16px rgba(0,0,0,.22), 0 2px 6px -2px rgba(0,0,0,.08)` (escuro: `.70` / `.50`).
  - Cartão sendo arrastado: `0 20px 40px -16px rgba(0,0,0,.22), 0 3px 8px -3px rgba(0,0,0,.08)` (escuro: `.70` / `.50`).
- **Foco visível:** anel de **2 px** `ring` com offset de 2 px em todo elemento interativo (`focus-visible:ring-2 ring-offset-2`). Campos em edição ativa ganham também um halo `0 0 0 3px` em `ring` com 8% (claro) ou 12% (escuro) de opacidade.
- Hover do cartão: só a borda muda, de `border` para `border-strong`. Nada de elevação.

### 3.5 Marca

Use os arquivos de `nerdojo-marca/`:

- `nerdojo-simbolo.svg`: símbolo com `fill="currentColor"`. Transforme num componente `<NerdojoMark className="size-6" />` (SVGR ou JSX inline). O símbolo é uma **faixa de quimono (obi) vista de frente**: duas metades da faixa, o nó entre elas marcado por dois cortes e as duas pontas caindo para o mesmo lado. **Não redesenhe, não espelhe, não arredonde e não adicione partes.**
- `nerdojo-logo.svg`: símbolo + "Nerdojo" já convertido em curvas (`currentColor`). As versões `-preto` e `-branco` servem para lugares sem CSS.
- Favicon: `favicon.svg` (símbolo branco sobre quadrado preto com raio 7/32), `favicon.ico` (16/32/48), `apple-touch-icon.png` (180), `favicon-192.png` e `favicon-512.png` (manifest).
- **O logo aparece uma única vez por tela**, no canto superior esquerdo: 24 px de símbolo + "Nerdojo" em 17/600, gap de 10 px.

### 3.6 Movimento

O movimento explica o que mudou. Ele nunca atrasa a pessoa nem chama atenção para si.

**Tokens** (em `src/index.css`, expostos no Tailwind). Nenhuma duração ou curva aparece solta no código:

| Token | Valor | Uso |
|---|---|---|
| `--duracao-micro` | 120 ms | hover, pressionar |
| `--duracao-padrao` | 200 ms | menus, cartões que mudam de lugar, painel do cartão, avisos |
| `--duracao-painel` | 300 ms | Dialog, AlertDialog e as gavetas do filtro e do menu da conta |
| `--duracao-acesso` | 750 ms | só a prévia e a headline da tela de acesso |
| `--fator-de-saida` | 0.7 | toda saída dura 70% da entrada |
| `--curva-entrada` | `cubic-bezier(0.16, 1, 0.3, 1)` | o que entra |
| `--curva-saida` | `cubic-bezier(0.7, 0, 0.84, 0)` | o que sai |
| `--curva-padrao` | `cubic-bezier(0.65, 0, 0.35, 1)` | o que muda de lugar ou de cor |
| `--intervalo-da-entrada` | 25 ms | distância entre um cartão e o próximo no primeiro carregamento |
| `--espera-do-esqueleto` | 300 ms | espera antes de mostrar o skeleton |

Os laços de espera (`Loader2` girando e o pulse do skeleton) são os do Tailwind.

**Regras:**

1. **Origem do toque.** Popover e DropdownMenu (filtro e menu da conta) crescem de 0.96 a 1 a partir do gatilho, com as variáveis de `transform-origin` do Radix.
2. **Interrompível.** Mudança de estado usa transição de CSS, não keyframes, e reverte no meio: fechar um painel que ainda abre volta do ponto em que ele estava. O único keyframe no fechamento (`permanecer`) não tem efeito visual: ele só avisa ao Radix quando pode desmontar.
3. **Continuidade.** Mudar a coluna pelo painel, reordenar, soltar e cancelar um arrasto animam o cartão de onde ele estava até onde ficou, e os vizinhos abrem e fecham espaço do mesmo jeito. Nada some e reaparece em outro lugar.
4. **Entrada escalonada** só no primeiro carregamento do quadro: fade + 4 px de subida, 25 ms entre cartões, no máximo 8 por coluna. Os demais entram juntos. Buscar o quadro de novo não anima.
5. **Doherty.** O skeleton só aparece depois de 300 ms de espera. Botão que espera o servidor mostra o estado pendente na hora.
6. **Fitts e Hick.** Alvos de 44 px no celular, o cartão inteiro é a alça de arrasto, "+ Novo cartão" ocupa a largura da coluna, o botão destrutivo fica longe do outro, e as listas de escolha vêm por uso.
7. **Von Restorff.** Um destaque por tela: um só botão primário, tags como única cor e vermelho só em ação destrutiva e em erro.
8. **Pico e fim.** Quando um cartão cai em "Dominei", o check se desenha (traço, 300 ms), o trecho de "Dominei" na linha de progresso cresce até o novo valor e o contador da coluna sobe. Se um painel cobre o quadro, o check e o contador esperam ele fechar. Sem confete e sem som.
9. **Frequência de uso.** Mover, reordenar e abrir cartão usam no máximo `--duracao-padrao`, inclusive o Sheet e a gaveta do cartão. Só a tela de acesso tem animação mais longa.
10. **Antecipação.** Botões e cartões vão a 0.98 ao pressionar, em `--duracao-micro`.
11. **Fora do escopo:** bounce, overshoot, squash and stretch, caminhos em arco e som. A exceção é a resistência nativa da gaveta no limite.
12. **Acessibilidade.** Com `prefers-reduced-motion`, tudo vira troca instantânea, em um ponto só: o bloco de `index.css` que zera os tokens. O JavaScript lê as durações dos mesmos tokens (`lib/movimento.ts`).

---

## 4. Telas (desktop de referência: 1440 px)

### 4.1 Entrar e Criar conta

A tela é dividida em duas metades lado a lado (`flex-wrap`; abaixo de 1080 px o painel direito some).

**Lado esquerdo (formulário):**
- Logo no canto superior esquerdo (padding 32/48).
- Formulário com `max-width: 400px`, centralizado na horizontal e **um pouco acima do centro vertical** (centro óptico: padding inferior ≈ 88 px a mais que o superior).
- **Entrar:** título "Entrar", subtítulo "Continue de onde você parou.", campos **E-mail** e **Senha**, botão **"Entrar"** e o texto "Ainda não tem conta? **Criar conta**".
- **Criar conta:** título "Criar conta", subtítulo "Entre no dojo e monte o seu quadro de treino.", campos **Nome** (placeholder "Como o grupo te chama?"), **E-mail** (placeholder "voce@email.com") e **Senha** (à direita do rótulo, em mono: "mín. 8 caracteres"), botão **"Criar conta"** e o texto "Já tem conta? **Entrar**".
- Campos com **44 px** de altura, texto 15 px, rótulo 14/500, gap de 22 px entre os blocos. Botão principal com 46 px. O campo de senha tem um botão de olho ("Mostrar senha" / "Ocultar senha") de 36×36.
- **Entrar:** à direita do rótulo "Senha", o link discreto **"Esqueceu a senha?"** (13 px, `muted-foreground`, sublinhado no hover), que leva a `/esqueci-a-senha`.
- **Depois de criar a conta** a pessoa **não** entra direto: vai para a tela "Confirme seu e-mail" (seção 4.12).
- **Erro de login:** alerta acima dos campos com o ícone `CircleAlert` e o texto **"E-mail ou senha inválidos."** (cores da seção 3.1). Os dois campos ganham borda `destructive` e `aria-invalid`. A mensagem é sempre genérica: nunca diga qual dos dois está errado.
- O erro de login é o mesmo para e-mail inexistente, senha errada **e conta com e-mail ainda não confirmado**. Abaixo do alerta, uma linha discreta: "Acabou de criar a conta? Confirme o e-mail antes de entrar. **Reenviar link**" (leva a `/confirmar-email/reenviar`).

**Lado direito (painel `aria-hidden`, só decorativo):**
- Fundo `card` com grade de **pontos** sutis: `radial-gradient(<dot> 1px, transparent 1.2px)` a cada 24 px. Dot: `#E6E6E3` no claro, `#232323` no escuro. Borda esquerda de 1 px.
- O painel é um `flex-col justify-between`, padding 56, formando **uma composição única**:
  1. **Topo: prévia miniatura do quadro**, uma caixa (`background`, borda, raio 12, padding 16) com uma linha em mono "12 de 30 dominados" + barra de progresso. Abaixo, as 3 colunas com 4 itens cada (título da coluna 12/500 + contador mono 11), cartões mini (padding 10, título 13/500 de uma linha com reticências, um chip de 19 px). Em "Estudando", o primeiro lugar fica **tracejado** (de onde o cartão saiu). "Dominei" aparece destacada como destino (fundo `muted` e contorno tracejado `border-strong`). Nela, um **espaço vazio** com a linha preta de 2 px no topo e, **flutuando sobre esse espaço**, o cartão "Verbos irregulares" (tag Inglês) girado 2° e com sombra. Os demais cartões da prévia vêm do conjunto da seção 4.13. O cartão arrastado **nunca cobre o texto de outros cartões**.
  2. **Base: headline "riscada"** alinhada à esquerda, em três linhas empilhadas (84/300, entrelinha 1):
     - "Quero aprender" e "Estudando" na cor `#BDBDB9` (claro) ou `#4A4A4A` (escuro), cada uma com um **risco grosso** na cor `foreground`, feito com `::after` em `position:absolute; left:-2px; right:-2px; top:0.535em; height:0.085em`. Esse valor deixa o risco **centralizado na altura das minúsculas (x-height) da Geist**: não use `text-decoration: line-through`, que fica baixo demais.
     - "Dominei." em `foreground`, peso 400, sem risco.
     - Linha de apoio, 26 px abaixo, em 20 px `muted-foreground`: **"Todo mestre já foi faixa branca."**
- **Movimento:** a prévia e a headline contam a mesma história, em um ciclo de ≈ 7 s que se repete com o próximo cartão:
  1. o cartão está no topo de "Quero aprender", e só essa linha da headline está em `foreground`;
  2. ele é levado (`--duracao-acesso`, girado 2°) até "Estudando": o risco corta "Quero aprender" da esquerda para a direita e "Estudando" acende;
  3. ele é solto em "Estudando", e um cartão novo entra no fim de "Quero aprender";
  4. ele é levado até "Dominei": o risco corta "Estudando" e "Dominei." acende. Esta é a composição descrita acima;
  5. ele é solto, ganha o check, e o contador e a barra avançam.

  Com `prefers-reduced-motion`, tudo fica parado na cena 4. O formulário não se move em nenhum caso.
- **Nada de** "Nerdojo" acima da headline nem logo dentro da prévia (o logo aparece uma vez só, no canto esquerdo).

### 4.2 Quadro (tela principal)

**Topo fixo:** o cabeçalho fica **preso no topo** (`sticky`) ao rolar, e a borda inferior dele é a **linha de progresso**. Com a página parada no início, o bloco tem fundo `background` liso. **Só depois que a página rolou**, ele fica translúcido, com um leve desfoque (`backdrop-blur`) do que passa por baixo. Nada focado pelo teclado fica escondido embaixo dele (`scroll-padding-top`).

**Cabeçalho (altura ≈ 62 px, padding 14/32):**
- Esquerda: logo.
- Centro: botão **"Filtrar"** (outline, ícone `ListFilter` e `kbd` "F" quando não há seleção). Quando há tags selecionadas: borda `foreground`, um badge mono com a quantidade, os **chips das tags selecionadas** (cada um com botão "x", `aria-label="Remover filtro <Tag>"`) e o botão ghost **"Limpar"**. **Nunca mostre todas as tags no topo.**
- Direita: o **texto do progresso**, o botão primário **"Novo cartão"** (ícone `Plus` e `kbd` "N" dentro do botão) e o avatar com iniciais (28 px) + `ChevronDown`, que abre o **menu da conta**.

**Menu da conta (DropdownMenu):** nome e e-mail no cabeçalho, depois **Tema** com 3 opções em ícones (`Sun` "Claro", `Moon` "Escuro", `Monitor` "Sistema"; o padrão é Sistema), **"Gerenciar tags"**, **"Trocar senha"** (seção 4.12) e **"Sair"**. Sair encerra a sessão em **todos os aparelhos**: abaixo de "Sair", uma linha em 12 px `muted-foreground` diz "Em todos os aparelhos".

**Confirmação ao sair (AlertDialog):** "Sair" não encerra a sessão direto. Abre um `AlertDialog` do app (nunca o `confirm()` do navegador) com o título **"Sair da conta?"**, o texto "Você vai precisar entrar de novo para ver o seu quadro." e os botões **"Cancelar"** (outline, com o foco inicial) e **"Sair"** (destrutivo, ícone `LogOut`).

**Linha de progresso:** é a própria borda inferior do cabeçalho, sem rótulo e sem linha à parte.
- 2 px de altura, dividida em três trechos **proporcionais à quantidade de cartões** em cada coluna, na ordem "Quero aprender" (`--progresso-aprender`), "Estudando" (`--progresso-estudando`) e "Dominei" (`foreground`). Sem espaço entre os trechos.
- `role="progressbar"`, com `aria-valuenow` = % dominado (0 a 100) e `aria-valuetext` "12 de 30 dominados".
- Quando os valores mudam, a largura dos trechos anima com `--duracao-painel` e `--curva-padrao`. No primeiro carregamento ela já aparece no lugar.

**Texto do progresso:** no cabeçalho, à esquerda de "Novo cartão", em Geist Mono 13 px: "**12**/30 · 40%" (`muted-foreground`, com o 12 em `foreground`). Passar o mouse, focar ou tocar abre um **Tooltip** pequeno, abaixo da linha de progresso, com "Quero aprender 11 · Estudando 7 · Dominei 12". Para leitores de tela, o nome é "12 de 30 dominados, 40%".

O valor é `cartões em Dominei / total de cartões`, sempre do **quadro inteiro**, mesmo com filtro. Com o quadro vazio, a linha é a borda comum (1 px, `border`) e o texto não aparece.

**Colunas:** grid de 3 colunas iguais, gap 24, padding 32/32/28.
- Cabeçalho da coluna: título grande (28/300) + contador mono. **Não há "+" no cabeçalho.**
- Cartões empilhados com gap de 10. Cada cartão é um `<button>`/`Card` (padding 14/16) com título, descrição de 2 linhas (se existir) e chips das tags.
- Na coluna "Dominei", cada cartão tem um **pequeno check** (círculo de 16 px em `foreground` com `Check` de 10 px na cor `background`) antes do título, e o título fica em peso 400. Ao cair na coluna, o check se desenha (seção 3.6). Sem confete.
- **No fim de cada coluna**, dois botões ghost discretos de 36 px de altura, um embaixo do outro e na largura da coluna (texto `muted-foreground`; no hover, fundo `muted` e texto `foreground`):
  - **"+ Novo cartão"**, que abre o **painel de criação** (seção 4.14) com aquela coluna já escolhida;
  - **"Só o título"**, o atalho rápido: os dois botões viram o **compositor inline** naquele lugar.
- **Compositor inline:**
  - Caixa com borda `border-strong` e halo de foco, input sem borda com o título (autofocus, máx. 100) e uma linha com o botão outline pequeno **"Adicionar"** (o primário da tela já é "Novo cartão"), o ghost **"Cancelar"**, o link **"Mais detalhes"** e o contador mono "n/100" à direita.
  - `Enter` cria o cartão no fim da coluna e mantém o compositor aberto e vazio para o próximo. `Esc` ou "Cancelar" fecham. Título vazio não cria nada.
  - **"Mais detalhes"** fecha o compositor e abre o painel de criação com o título já digitado e a mesma coluna.
- Clicar num cartão abre o **painel do cartão** (seção 4.4) e muda a URL para `/cartoes/<id>` (seção 7).

**Rodapé (borda superior, 12/32, texto 12 `muted-foreground`):** à esquerda, os atalhos `N` Novo cartão · `F` Filtrar · `?` Atalhos; à direita, a dica "`Espaço` para pegar, `←` `→` `↑` `↓` para mover".

### 4.3 Filtro por tags (Popover + Command)

- O botão "Filtrar" (ou a tecla `F`) abre um **Popover** de 300 px alinhado à esquerda do botão.
- Dentro há um **Command** com:
  - um input de busca com ícone `Search` e placeholder **"Buscar tag…"**;
  - um cabeçalho "Tags" com o total em mono à direita;
  - a lista (`max-height` ≈ 304 px, com rolagem) com **as selecionadas primeiro** e depois as demais por uso (mais cartões primeiro e, no empate, ordem alfabética). Cada item tem **Checkbox**, ponto colorido, nome e a contagem de cartões em mono;
  - um rodapé com o link **"Gerenciar tags"** e a dica `↵` marcar · `Esc`.
- O filtro precisa funcionar bem com 20 ou mais tags (busca + rolagem). Enter alterna o item destacado e o popover **não fecha** ao marcar.
- **Regra do filtro: OU.** Aparece todo cartão que tenha **qualquer uma** das tags selecionadas.
- Com filtro ativo, o contador de cada coluna vira "**n de total**" (ex.: "1 de 11"). O progresso continua mostrando o quadro inteiro.
- Persista o filtro na URL (`?tags=<id>,<id>`, usando os ids das tags) para que ele sobreviva ao recarregar a página.

### 4.4 Painel do cartão (Sheet lateral à direita)

- Usa o `Sheet` do lado direito, com **520 px** de largura, overlay da seção 3.1, borda esquerda e uma sombra lateral suave.
- **Cabeçalho (56 px):** à esquerda, em mono 12, "Cartão · <coluna>"; à direita, o status de salvamento ("Salvando…" ou `Check` + "Salvo") e o botão fechar (`X`, `aria-label="Fechar painel"`).
- **Corpo (padding 24/28, gap 24):**
  1. **Título editável inline**: textarea que cresce com o texto, 28/400, tracking −0.035em, máx. 100. Embaixo, à direita, em mono: "n/100 · Enter salva". `Enter` salva e tira o foco; `Shift+Enter` não quebra linha.
  2. **Coluna:** `ToggleGroup` segmentado de 3 opções (fundo `muted`, item ativo `card` com sombra mínima), com "Quero aprender", "Estudando" e "Dominei". Trocar a opção move o cartão para o **fim** da coluna escolhida.
  3. **Tags:** rótulo + contador mono "n/10". O campo funciona como um combobox com os chips já aplicados (cada um com "x") e um input. **Ao focar ou clicar no campo**, antes de digitar, abre logo abaixo uma lista **Command** com **todas as tags da conta**:
     - cada item tem ponto colorido, nome e "n cartões"; as já aplicadas aparecem marcadas com `Check`. As mais usadas vêm primeiro e, no empate, em ordem alfabética. A ordem não muda enquanto a lista está aberta;
     - digitar **só filtra** a lista. Se não existir tag com aquele nome exato (sem diferenciar maiúsculas), aparece depois das encontradas o item **"Criar tag" + prévia do chip "Espanhol"** com `kbd` `↵` e, logo abaixo dele, o **seletor de cor**: 8 círculos de 22 px. O selecionado tem anel duplo (`0 0 0 2px card, 0 0 0 4px foreground`). Com "Criar tag" em destaque, `Tab` alterna a cor;
     - `↑` `↓` navegam e `Enter` aplica o item em destaque, ou tira a tag se ela já estava aplicada. **A lista não fecha ao aplicar.** `Esc` fecha só a lista;
     - sem nenhuma tag na conta: "Você ainda não tem tags. Digite um nome para criar a primeira.";
     - a cor sugerida para uma tag nova é a da paleta **menos usada** até ali;
     - ao chegar em 10 tags, o campo mostra a dica "Máximo de 10 tags" e só dá para tirar as aplicadas.
  4. **Descrição:** `Textarea` ampla (mín. 200 px, redimensionável na vertical), 14/1.6, contador mono "n/2000".
  5. Uma linha em mono 11 `muted-foreground`: "Criado em 28 nov · movido para Estudando em 3 dez", a partir de `criadoEm` e `movidoEm` do cartão (datas em pt-BR com `Intl.DateTimeFormat`, fuso do navegador). Se `movidoEm` for igual a `criadoEm`, mostre só "Criado em 28 nov".
- **Rodapé (borda superior):** à esquerda, o botão ghost **"Excluir cartão"** com `Trash2`, texto `destructive`; à direita, "`Esc` fecha".
- **Salvamento automático** com debounce de 600 ms e atualização otimista. A edição na API é **substituição completa** (`PUT` com `titulo`, `descricao` e `tagIds` juntos): monte o corpo com o estado atual do cartão inteiro, não só do campo alterado. Trocar a coluna no ToggleGroup usa a rota de **mover**, não a de editar. Se der erro, mostre um toast e desfaça a mudança.
- "Excluir cartão" abre um **AlertDialog**: título "Excluir cartão?", texto "**<título>** será excluído. Essa ação não pode ser desfeita.", botões "Cancelar" e **"Excluir cartão"** (destrutivo).

### 4.5 Gerenciar tags (Dialog)

- Abre pelo menu da conta ou pelo rodapé do filtro. Dialog de **600 px**, raio 12.
- **Cabeçalho:** "Gerenciar tags" (22/400) e, embaixo, "**N** tags. A cor aparece nos cartões e no filtro." Botão fechar à direita.
- **Barra:** input de busca ("Buscar tag…") e o botão outline **"Nova tag"**.
- **Tabela/lista** com as colunas `Cor | Nome | Cartões | ações` (cabeçalho em 11 px `muted-foreground`) e linhas de 44 px:
  - **Cor:** botão com o ponto de 14 px + `ChevronDown`. Ao clicar, a linha se expande logo abaixo com os 8 círculos de cor (o mesmo seletor da seção 4.4) e o texto "Muda em N cartões". A linha expandida ganha fundo `muted`.
  - **Nome:** input sem borda que mostra a borda `border` no hover e `border-strong` com halo no foco. Salva no blur ou com `Enter`. Nome vazio ou duplicado volta ao valor anterior e mostra uma mensagem inline.
  - **Cartões:** "1 cartão" ou "N cartões" em mono, alinhado à direita.
  - **Excluir:** botão com ícone `Trash2` (`aria-label="Excluir tag <nome>"`).
- **Rodapé:** "Mudanças salvas automaticamente" à esquerda e o botão primário **"Concluído"** à direita.
- Ordem da lista: mais usadas primeiro e, no empate, ordem alfabética.

### 4.6 Confirmação de exclusão de tag (AlertDialog)

- Fica sobre o Dialog de tags, com uma segunda camada de overlay. Largura de 420 px.
- Título: **"Excluir tag?"**
- Texto: "A tag **[chip Inglês]** será removida de **7 cartões**. Os cartões continuam no quadro." Use "1 cartão" no singular. Com 0 cartões: "A tag **[chip]** não está em nenhum cartão."
- Botões: **"Cancelar"** (outline) e **"Excluir tag"** (fundo `destructive` e texto `destructive-foreground`). O foco inicial vai para "Cancelar".

### 4.7 Arrastar e soltar

Use **@dnd-kit**: um `DndContext` com `closestCorners`, um `SortableContext` por coluna e um `DragOverlay`.
- **Sensores:** `PointerSensor` (ativa depois de 6 px de distância, para não brigar com o clique), `TouchSensor` (ativa depois de 200 ms de pressão, com tolerância de 5 px) e `KeyboardSensor` com `sortableKeyboardCoordinates`.
- **Visual durante o arrasto:**
  - o cartão que está "levantado" aparece no `DragOverlay` com `rotate(2deg)`, borda `border-strong`, a sombra da seção 3.4 e `cursor: grabbing`;
  - o lugar de origem fica como um espaço **tracejado** (`border-dashed border-strong`, mesma altura do cartão);
  - a **coluna de destino** ganha fundo `muted` e um contorno tracejado `border-strong` com raio 12;
  - o contador das colunas só muda quando o cartão é solto;
  - uma **linha de 2 px** na cor `foreground` mostra exatamente onde o cartão vai cair, e abre-se um espaço vazio da altura do cartão. O cartão arrastado nunca cobre o texto de outros cartões.
- **Teclado:** foco no cartão, `Espaço` pega, `↑` `↓` mudam a posição, `←` `→` mudam de coluna, `Espaço` solta e `Esc` cancela. Enquanto arrasta, mostre uma pílula fixa centralizada perto do rodapé (fundo `foreground`, texto `background`, 13 px): "Movendo para **Dominei**, posição 2 de 6 · ←→ coluna · ↑↓ posição · Espaço solta · Esc cancela".
- **Anúncios para leitor de tela** (`announcements` do dnd-kit) em pt-BR:
  - ao pegar: "Cartão <título> pego. Use as setas para mover e Espaço para soltar."
  - ao mover: "<título> em <coluna>, posição <n> de <total>."
  - ao soltar: "<título> solto em <coluna>, posição <n>."
  - ao cancelar: "Movimento cancelado. <título> voltou para <coluna>."
- **Persistência:** atualização otimista via react-query. Se a API falhar, o cartão volta ao lugar de origem e aparece o toast de erro (seção 4.9).
- **Posição:** quem calcula é o **backend**. O front só informa a coluna de destino e os vizinhos (`depoisDeCartaoId` = o cartão que fica imediatamente acima; `antesDeCartaoId` = o que fica imediatamente abaixo; os dois `null` = fim da coluna). O campo `posicao` que vem da API é texto ordenável: ordene os cartões de cada coluna por ele com comparação **ordinal** de strings (`a < b`, nunca `localeCompare`). Na atualização otimista, reordene a lista local na posição solta sem inventar `posicao`; o valor real chega no refetch.

### 4.8 Estados vazios

1. **Quadro novo (nenhum cartão):** as colunas não aparecem. No centro da tela, empilhados:
   - uma ilustração tipográfica (`aria-hidden`) em 64/300 com tracking −0.055em, centralizada: "Quero aprender" (`foreground`), "Estudando" (`#A8A8A4` no claro, `#5A5A5A` no escuro) e "Dominei" (`#D6D6D2` no claro, `#333333` no escuro);
   - o título **"O que você quer aprender primeiro?"** (26/400);
   - o texto "Comece por um assunto. Ele entra em “Quero aprender” e você move quando começar a estudar." (14, `muted-foreground`);
   - um input de 46 px (placeholder **"Ex.: Inglês para viagem"**) e o botão primário **"Criar cartão"**, que cria o cartão em "Quero aprender";
   - a linha "Sugestões:" com 4 chips clicáveis de áreas diferentes (**Inglês**, **Violão**, **Finanças pessoais**, **Programação**), que preenchem o input.
   - "Criar cartão" é o único primário: o "Novo cartão" do topo fica outline.
   - A borda do topo é a comum, e o texto do progresso não aparece (seção 4.2).
2. **Coluna vazia (com outras colunas preenchidas):** uma caixa tracejada (`border-strong`, padding 28/20, texto 13 centralizado `muted-foreground`). Em "Quero aprender": "Nada por aqui. Adicione o próximo assunto que quer aprender." Em "Estudando": "Nada em estudo ainda. Arraste um cartão para cá quando começar." Em "Dominei": "Suas conquistas aparecem aqui." O botão "+ Novo cartão" continua logo abaixo.
3. **Filtro sem resultado:** os cabeçalhos das colunas continuam visíveis (contadores "0 de N") e, embaixo, uma caixa tracejada ocupando as 3 colunas, com padding 72, contendo o ícone `SearchX`, "Nenhum cartão com a tag **Francês**" (com várias tags: "com essas tags"), o texto "Escolha outra tag ou limpe o filtro para ver o quadro inteiro." e o botão outline **"Limpar filtro"**. Nesse estado não aparece "+ Novo cartão".

### 4.9 Carregando e erro

- **Carregando:** os títulos das colunas aparecem normalmente. Depois de 300 ms de espera, os contadores e o texto do progresso viram `Skeleton`. A borda do topo é a comum. Cada coluna mostra 3, 2 e 3 cartões-esqueleto no formato real do cartão: uma barra de título de 12 px com 72/58/80% de largura, duas linhas de descrição de 8 px (100% e 64%) e dois chips de 56×20 e 44×20. Use a cor `muted`, sem shimmer chamativo (no máximo um pulse suave, respeitando `prefers-reduced-motion`).
- **Erro (Sonner):** toast no canto inferior direito, acima do rodapé, com 380 px de largura, fundo `card`, borda e a sombra da seção 3.4. Leva o ícone `CircleAlert` na cor `destructive`, o texto **"Não foi possível mover o cartão. Tente de novo."** e um botão `X` para fechar. Some sozinho depois de 6 s. Use o mesmo padrão para as outras falhas:
  - "Não foi possível salvar o cartão. Tente de novo."
  - "Não foi possível excluir o cartão. Tente de novo."
  - "Não foi possível criar a tag. Tente de novo."
  - "Sem conexão. Suas mudanças serão enviadas quando a internet voltar." (o TanStack Query pausa as mutations offline e as retoma ao reconectar; não persista nada no navegador)
  - "Muitas tentativas. Tente de novo em N segundos." para `429` em login e cadastro (N vem do header `Retry-After`)
  - A mensagem do `detail` da API (já em português) para `409` de regra de negócio, como limite de tags ou de cartões
- Se o carregamento do quadro falhar, mostre no lugar das colunas: "Não foi possível carregar o seu quadro." e o botão "Tentar de novo".

### 4.10 Atalhos de teclado

| Tecla | Ação |
|---|---|
| `N` | abre o painel de criação em "Quero aprender" |
| `F` | abre o filtro |
| `?` | abre o Dialog "Atalhos" com esta tabela |
| `Esc` | fecha o que estiver aberto (popover, sheet, dialog, compositor) |
| `Espaço` / setas | arrastar por teclado (seção 4.7) |

Atalhos de uma letra **não disparam** quando o foco está em input, textarea ou `contenteditable`, nem quando há modificadores (Ctrl, Cmd ou Alt).

### 4.11 Mobile (390 px)

- **Topo fixo:** cabeçalho, linha de progresso e abas das colunas ficam presos no topo. A lista passa por baixo, com uma borda de 1 px sob as abas e o mesmo desfoque da seção 4.2, só depois de rolar.
- **Cabeçalho de 60 px:** logo (símbolo de 22 px), botão de filtro (44×44, ícone) e avatar de 32 px dentro de uma área de toque de 44×44.
- **Progresso:** só a linha segmentada, sob o cabeçalho. O texto fica no **menu da conta**, numa linha "Progresso" logo abaixo do nome e do e-mail, e tocar nele abre o mesmo Tooltip. Com o quadro vazio, essa linha não aparece.
- **Colunas viram abas** (`Tabs`, 48 px de altura, rolagem horizontal se não couberem): "Quero aprender **11**", "Estudando **7**", "Dominei **12**", com o contador em mono. A aba ativa tem sublinhado de 2 px `foreground`; as inativas ficam em `muted-foreground`.
- Dá para **trocar de coluna com swipe horizontal** sobre a lista, usando scroll-snap (`overflow-x: auto; scroll-snap-type: x mandatory`, um painel por coluna), sincronizado com as abas. Embaixo da lista ficam o indicador de página (3 pontos, o ativo vira uma pílula de 18×6) e o texto "Deslize para trocar de coluna", que aparece só nas 3 primeiras visitas.
- Cartões com título de 15 px, descrição de 13.5 px e raio 10.
- **Botão flutuante "+"** de 56 px, redondo, fundo `primary`, a 20 px da direita e 28 px do fundo + `env(safe-area-inset-bottom)`, com `aria-label="Novo cartão em <coluna ativa>"`. Ele abre a criação de cartão (seção 4.14) com a coluna ativa já escolhida. No fim da lista, o botão discreto **"Só o título"** abre o compositor inline.
- **O painel do cartão abre de baixo para cima** (`Drawer` do shadcn/vaul) com ≈ 85% da altura, raio superior de 18 px e alça de 40×4. O conteúdo é o mesmo do Sheet: título 24/400, coluna em segmentado de 38 px, tags (chips + botão tracejado "+ Adicionar tag", que abre o Command em tela cheia, com todas as tags já na lista e sem fechar ao aplicar), descrição e o rodapé com "Excluir cartão" e "Salvo".
- **De baixo para cima (`Drawer`)** também: o **filtro de tags**, o **menu da conta** e a **criação de cartão**. Todos têm alça de 40×4, itens com área de toque de pelo menos 44 px, raio superior de 18 px, altura máxima de 85% da tela e **fecham ao arrastar para baixo**. O filtro abre sem focar a busca, para o teclado não cobrir a lista. O conteúdo é o mesmo do Popover e do DropdownMenu.
- **Atualizar puxando para baixo** é o gesto nativo do navegador: a página não o bloqueia nem o imita. Só enquanto um cartão é arrastado no toque vale `overscroll-behavior-y: contain`, para o gesto não recarregar a página no meio do arrasto. Voltar para a aba busca o quadro de novo (`refetchOnWindowFocus`).
- No toque, arrastar entre colunas acontece **dentro da coluna** (reordenar). Para mudar de coluna, o caminho principal é o seletor "Coluna" do painel.
- Áreas de toque de no mínimo **44×44** em tudo.

### 4.12 Conta: confirmação de e-mail, senha esquecida e troca de senha

Todas as telas abaixo, exceto "Trocar senha", usam o **mesmo layout de Entrar/Criar conta** (formulário à esquerda, painel com a headline riscada à direita), com título 52/300 e subtítulo em `muted-foreground`. As respostas da API são **genéricas de propósito** (para não revelar quem tem conta): o front nunca diz "esse e-mail não existe".

1. **Confirme seu e-mail** (`/confirme-seu-email`, logo após criar a conta):
   - Ícone `MailCheck` 24 px, título "Confirme seu e-mail", texto "Se **voce@email.com** puder receber, enviamos um link para lá. Ele vale por 24 horas." (o e-mail vem do formulário de cadastro, via estado da navegação; se a página for aberta direto, mostre "no seu e-mail").
   - Botão outline **"Reenviar link"** com espera de 60 s depois de cada envio (o botão mostra "Reenviar em 0:42" em mono) e o link "Voltar para Entrar".
2. **Reenviar confirmação** (`/confirmar-email/reenviar`): campo E-mail + **"Reenviar link"**. Depois do envio, sempre: "Se existir uma conta com esse e-mail aguardando confirmação, enviamos um novo link."
3. **Confirmar o e-mail** (`/confirmar-email#conta=…&token=…`, aberto pelo link do e-mail):
   - Ao abrir, leia `conta` e `token` de `location.hash`, guarde só em memória e **apague-os da barra de endereço na hora** (`history.replaceState`). Não chame a API ao abrir.
   - Título "Confirme seu e-mail", subtítulo "Digite a senha que você criou no cadastro.", campo **Senha**, botão **"Confirmar e-mail"** (com `Loader2` enquanto envia; sem giro com `prefers-reduced-motion`) e o link "Não lembra a senha? **Criar uma nova**" (leva a `/esqueci-a-senha`, que também confirma o e-mail).
   - A senha é pedida para que ninguém ative uma conta que outra pessoa criou com o e-mail dela.
   - Sucesso: `CircleCheck`, título "E-mail confirmado", texto "Agora é só entrar e montar o seu quadro." e botão primário **"Entrar"**.
   - Falha (`400` sem `errors`: link inválido, usado ou vencido, ou senha errada; a API não diz qual): alerta acima do campo com `CircleAlert` e "O link é inválido ou venceu, ou a senha está incorreta.". O campo continua na tela para tentar de novo, com o botão outline **"Reenviar link"** abaixo.
   - Aberta sem `conta` ou `token`: mostre direto "Link inválido ou vencido" e o botão **"Reenviar link"**.
4. **Esqueci a senha** (`/esqueci-a-senha`): título "Esqueceu a senha?", subtítulo "Informe o e-mail da conta e enviamos um link para criar uma nova.", campo E-mail, botão **"Enviar link"** e "Lembrou? **Entrar**". Depois do envio, o formulário dá lugar a: `MailCheck`, "Confira seu e-mail" e "Se existir uma conta com **voce@email.com**, enviamos um link. Ele vale por 1 hora.", com "Reenviar" (mesma espera de 60 s).
5. **Redefinir senha** (`/redefinir-senha#conta=…&token=…`, aberto pelo link do e-mail):
   - Leia e apague `conta` e `token` do endereço ao abrir, como no item 3.
   - Título "Nova senha", campos **Nova senha** ("mín. 8 caracteres" em mono à direita do rótulo) e **Confirmar nova senha**, botão **"Salvar nova senha"**.
   - Erro de senha fora da regra (`400` com `errors.novaSenha`): embaixo do campo.
   - Sucesso: "Senha alterada. Por segurança, você saiu de todos os aparelhos." e botão **"Entrar"**.
   - Link inválido, usado ou vencido: "Link inválido ou vencido" e o botão **"Pedir novo link"** (leva a `/esqueci-a-senha`).
6. **Trocar senha** (logado): item **"Trocar senha"** no menu da conta, entre "Gerenciar tags" e "Sair". Abre um **Dialog** de 440 px com **Senha atual**, **Nova senha** e **Confirmar nova senha**, e os botões "Cancelar" e **"Trocar senha"**.
   - Senha atual errada: `409`, erro embaixo do campo: "Senha atual incorreta.". Depois de 10 tentativas em uma hora vem `429`: toast "Muitas tentativas. Tente de novo mais tarde."
   - Sucesso: fecha o dialog e mostra o toast "Senha alterada. As outras sessões foram encerradas." A sessão atual continua (a API devolve um cookie novo).
7. **Limite de pedidos (`429`)** em criar conta, reenviar, esqueci a senha, confirmar e redefinir: alerta acima do formulário com "Muitas tentativas. Tente de novo em N minutos.", com N vindo de `Retry-After` arredondado para cima. Vale para qualquer e-mail, com ou sem conta.
8. **Sessão encerrada em outro lugar:** se a pessoa saiu, trocou ou redefiniu a senha em outro aparelho, a próxima chamada recebe `401`. Vá para `/entrar` com o aviso no topo do formulário (fundo `muted`, ícone `Info`): "Sua sessão terminou. Entre de novo."

### 4.13 Conteúdo de exemplo (prévias, estados e textos)

Use este conjunto em toda prévia, placeholder e exemplo (painel do login, prévias e qualquer dado ilustrativo). Ele mostra que o Nerdojo serve para qualquer assunto:

| Cartão | Tag (cor) | Coluna |
|---|---|---|
| Verbos irregulares | Inglês (azul) | Estudando |
| Acordes com pestana | Violão (laranja) | Quero aprender |
| Reserva de emergência | Finanças (verde) | Dominei |
| Docker Compose | Programação (violeta) | Dominei |
| Anatomia do coração | Medicina (vermelho) | Estudando |
| Crase sem medo | Português (âmbar) | Quero aprender |
| Fotografia no modo manual | Fotografia (ciano) | Quero aprender |
| Treino de corrida 5 km | Corrida (rosa) | Estudando |

- Nas prévias, use no máximo 2 cartões de Programação no meio dos outros.
- Nenhum texto da interface pressupõe que a pessoa programa (nada de "stack", "deploy", "commit" nos textos visíveis).

### 4.14 Criar cartão (painel em modo criação)

- **Abre por:** botão "Novo cartão" do topo, tecla `N`, "+ Novo cartão" da coluna, "Mais detalhes" do compositor e o botão "+" do celular. É o mesmo painel da seção 4.4 (Sheet no desktop, Drawer no celular), com os mesmos campos: **título** (com o foco inicial e o placeholder "Título do cartão"), **coluna**, **tags** e **descrição**. A coluna já vem escolhida: a de onde a pessoa veio ou, pelo topo e pela tecla `N`, "Quero aprender".
- Cabeçalho: "Novo cartão" em mono 12 e o botão fechar. Não há status de salvamento, datas nem "Excluir cartão".
- **Nada é salvo até "Criar cartão".** Uma tag nova criada ali também só é enviada junto com o cartão. Rodapé: **"Cancelar"** (outline) e **"Criar cartão"** (primário). `Enter` no título também cria.
- Título vazio ao criar: o campo fica em erro com "O título do cartão deve ter entre 1 e 100 caracteres." e recebe o foco.
- O cartão entra no fim da coluna escolhida, o painel fecha e o foco vai para o cartão novo, que aparece mesmo com um filtro que não o inclua.
- **Cancelar, `Esc`, o "X", clicar fora ou arrastar para baixo** com título, descrição ou tag preenchidos abrem um `AlertDialog`: **"Descartar cartão?"**, "O que você preencheu será perdido.", com os botões **"Continuar editando"** (outline, foco inicial) e **"Descartar cartão"** (destrutivo). Sem nada preenchido, fecha direto.

### 4.15 Título da aba e prévia do link

- **Título da aba:** "<tela> · Nerdojo". As telas são "Entrar", "Criar conta", "Confirme seu e-mail", "Reenviar link", "Esqueceu a senha?", "Nova senha" e "Quadro". Com o painel de um cartão aberto, o título do cartão: "Verbos irregulares · Nerdojo".
- **Open Graph** no `index.html`, igual para qualquer link: `og:title` "Nerdojo", `og:description` "O dojo onde você treina até dominar cada assunto.", `og:type` "website", `og:locale` "pt_BR", `og:image` e `twitter:card` "summary_large_image". Nenhum dado de cartão nem de conta aparece na prévia.
- **`public/og.png`** (1200×630): fundo claro com a grade de pontos, o logo no canto superior esquerdo e a headline riscada "Quero aprender / Estudando / Dominei.".
- A `og:image` precisa de URL absoluta. O build usa `APP_URL_PUBLICA`, a mesma variável que define a `App:UrlPublica` da API.

---

## 5. Acessibilidade (obrigatório)

- Contraste **WCAG AA** nos dois temas. Os pares da seção 3 já passam; não use cinzas mais claros que `muted-foreground` para texto.
- Foco visível com anel de 2 px em tudo (seção 3.4), e ordem de foco lógica. Sheet, Dialog e Drawer prendem e devolvem o foco.
- Botões só com ícone sempre levam `aria-label` em pt-BR.
- Ícones decorativos com `aria-hidden`. O painel visual do login é `aria-hidden`.
- Arrastar funciona por teclado, com anúncios em pt-BR (seção 4.7).
- Erros de formulário com `aria-invalid` e `aria-describedby` apontando para a mensagem.
- `prefers-reduced-motion`: nada se move (seção 3.6, regra 12).
- `lang="pt-BR"` no `<html>`.

---

## 6. Validação (zod no cliente, espelhando o backend)

O backend é a fonte da verdade e valida tudo de novo. O zod do front só antecipa o erro com **os mesmos limites** do backend:

| Campo | Regra (igual ao backend) | Mensagem |
|---|---|---|
| Nome (cadastro) | 2–80 caracteres, depois de `trim`, sem quebra de linha | "O nome deve ter entre 2 e 80 caracteres." |
| E-mail | formato válido, máx. 254, minúsculas | "Informe um e-mail válido." |
| Senha | 8–128 caracteres | "A senha deve ter entre 8 e 128 caracteres." |
| Nova senha (redefinir e trocar) | 8–128, igual à confirmação, diferente da atual (trocar) | "As senhas não conferem." / "A nova senha deve ser diferente da atual." |
| Título do cartão | 1–100, depois de `trim`, sem quebra de linha | "O título do cartão deve ter entre 1 e 100 caracteres." |
| Descrição | 0–2000 (quebras de linha permitidas) | (o contador impede passar do limite) |
| Tags por cartão | máx. 10, sem repetir | "O cartão pode ter no máximo 10 tags." |
| Nome da tag | 1–30, único na conta sem diferenciar maiúsculas | "Já existe uma tag com esse nome." (`409`) |
| Cor da tag | uma das 8 chaves da seção 3.2 | — |

**Cotas por conta (backend, `409`):** no máximo **100 tags** e **1000 cartões**. Ao receber o `409`, mostre o `detail` da API num toast. No Gerenciar tags, mostre "N de 100" ao lado do total.

**Erros da API (`application/problem+json`):** veja a seção 9.

## 7. Estrutura de pastas

Regra do projeto: **domínio em português** (tipos, funções, hooks e componentes do negócio), **conceitos técnicos e de UI genérica em inglês** (`ui/` do shadcn, `Kbd`, `Popover`, hooks utilitários).

```
src/
  api/            cliente.ts (fetch + credentials + ProblemDetails), contas.ts, quadro.ts, cartoes.ts, tags.ts
  components/
    marca/        NerdojoMark.tsx, NerdojoLogo.tsx
    quadro/       Quadro.tsx, Coluna.tsx, CartaoItem.tsx, CartaoArrastado.tsx, CompositorDeCartao.tsx,
                  IndicadorDeQueda.tsx, QuadroVazio.tsx, ColunaVazia.tsx, FiltroSemResultado.tsx,
                  QuadroCarregando.tsx, LinhaDeProgresso.tsx, TextoDoProgresso.tsx, DicaDeTeclado.tsx
    filtro/       FiltroDeTags.tsx, TagsSelecionadas.tsx
    cartao/       PainelDoCartao.tsx (desktop), GavetaDoCartao.tsx (mobile), SeletorDeTags.tsx, SeletorDeCor.tsx
    tags/         GerenciarTags.tsx, ExcluirTag.tsx
    conta/        LayoutDeAcesso.tsx, FormularioDeEntrada.tsx, FormularioDeCadastro.tsx,
                  HeadlineRiscada.tsx, PreviaDoQuadro.tsx, MenuDaConta.tsx,
                  AvisoDeEmailEnviado.tsx, ReenviarEm.tsx, TrocarSenha.tsx
    ui/           (shadcn)
    TagChip.tsx, Kbd.tsx, DialogoDeAtalhos.tsx
  hooks/          useHotkeys.ts, useFiltroDoQuadro.ts (URL), useIsMobile.ts
  lib/            colunas.ts (ids + rótulos), coresDeTag.ts, datas.ts (pt-BR), linkDoEmail.ts (lê e apaga o #)
  routes/         Entrar.tsx, CriarConta.tsx, ConfirmeSeuEmail.tsx, ConfirmarEmail.tsx, ReenviarConfirmacao.tsx,
                  EsqueciASenha.tsx, RedefinirSenha.tsx, QuadroPage.tsx
```

`lib/colunas.ts` é a única fonte dos nomes das colunas. Os ids são **exatamente** os valores da API:

```ts
export const COLUNAS = [
  { id: 'QueroAprender', rotulo: 'Quero aprender' },
  { id: 'Estudando',     rotulo: 'Estudando' },
  { id: 'Dominei',       rotulo: 'Dominei' },
] as const;
```

Rotas públicas: `/entrar`, `/criar-conta`, `/confirme-seu-email`, `/confirmar-email`, `/confirmar-email/reenviar`, `/esqueci-a-senha` e `/redefinir-senha`. Rotas protegidas: `/` (quadro) e `/cartoes/:id` (quadro com o painel daquele cartão aberto). As telas abertas por link do e-mail funcionam mesmo com sessão aberta.

**Link de cartão:** abrir ou fechar o painel muda a URL entre `/` e `/cartoes/:id`, sem recarregar o quadro e mantendo o filtro (`?tags=`). Voltar no navegador fecha o painel. Cartão que não existe ou é de outra conta (o front não sabe a diferença): o quadro abre em `/` com o toast **"Cartão não encontrado."**.

**Voltar para onde estava:** sem sessão (`401` em `GET /api/v1/contas/atual`), ou quando ela termina, vá para `/entrar?voltar=<caminho>`, com o caminho e o filtro de onde a pessoa estava (sem `voltar` quando era `/`). Quem escolhe sair vai para `/entrar`, sem `voltar`. Depois de entrar, ou se já houver sessão, `/entrar`, `/criar-conta` e `/confirme-seu-email` levam para esse caminho ou, sem ele, para `/`. Contra redirecionamento aberto, só vale endereço do quadro: `/` ou `/cartoes/<id>`, com a query opcional, sem `://`, `\`, `#` nem caractere de controle. Qualquer outro valor leva para `/`.

## 8. Modelo de dados (igual ao JSON da API, camelCase)

```ts
type Coluna = 'QueroAprender' | 'Estudando' | 'Dominei';
type CorDeTag = 'azul' | 'verde' | 'ambar' | 'vermelho' | 'violeta' | 'rosa' | 'ciano' | 'laranja';

interface Conta { id: string; nome: string; email: string }
interface Tag { id: string; nome: string; cor: CorDeTag; quantidadeDeCartoes: number }
interface Cartao {
  id: string;
  titulo: string;            // 1–100
  descricao: string | null;  // 0–2000
  coluna: Coluna;
  posicao: string;           // texto ordenável (fractional indexing); ordenar por comparação ordinal
  tagIds: string[];          // máx. 10; nome e cor vêm de GET /tags
  criadoEm: string;          // ISO 8601 UTC
  movidoEm: string;          // ISO 8601 UTC, última troca de coluna
}
interface QuadroDto { colunas: { coluna: Coluna; cartoes: Cartao[] }[] }  // sempre as 3, na ordem
```

O cartão traz só `tagIds`: junte com a lista de `GET /api/v1/tags` no front. Assim, renomear ou mudar a cor de uma tag atualiza o quadro só invalidando a query de tags.

Todo dado é **isolado por conta** no backend. O front **nunca** envia id de conta ou de tenant.

## 9. Contrato da API (REST, JSON camelCase, prefixo `/api/v1`)

| Método e rota | Corpo | Resposta |
|---|---|---|
| `POST /api/v1/contas/cadastro` | `{ nome, email, senha }` | `202` **sempre igual**, sem cookie (mesmo se o e-mail já existir) · `400` · `429` |
| `POST /api/v1/contas/confirmar-email` | `{ conta, token, senha }` | `204`, sem cookie · `400` link inválido, usado ou vencido, ou senha errada (a mesma resposta) · `429` |
| `POST /api/v1/contas/reenviar-confirmacao` | `{ email }` | `202` sempre igual · `400` e-mail em formato inválido · `429` |
| `POST /api/v1/contas/login` | `{ email, senha }` | `204` + cookie · `401` "E-mail ou senha inválidos" (sempre genérico, inclusive para e-mail não confirmado) · `429` |
| `POST /api/v1/contas/esqueci-a-senha` | `{ email }` | `202` sempre igual · `400` e-mail em formato inválido · `429` |
| `POST /api/v1/contas/redefinir-senha` | `{ conta, token, novaSenha }` | `204` (encerra todas as sessões, confirma o e-mail e não abre sessão) · `400` link inválido, usado ou vencido, ou senha fora da regra · `429` |
| `POST /api/v1/contas/trocar-senha` | `{ senhaAtual, novaSenha }` | `204` + cookie novo (as outras sessões caem) · `400` · `409` senha atual incorreta · `429` |
| `POST /api/v1/contas/logout` | — | `204` (apaga o cookie e encerra as sessões da conta em todos os aparelhos) |
| `GET /api/v1/contas/atual` | — | `200 Conta` · `401` sem sessão |
| `GET /api/v1/quadro` | — (opcional `?tagIds=a&tagIds=b`) | `200 QuadroDto` |
| `POST /api/v1/cartoes` | `{ titulo, descricao?, tagIds?, coluna? }` (sem `coluna` = `QueroAprender`) | `201` com o id (entra no **fim** da coluna) · `400` · `404` tag inexistente · `409` cota |
| `PUT /api/v1/cartoes/{id}` | `{ titulo, descricao, tagIds }` (**substituição completa**) | `204` · `400` · `404` |
| `POST /api/v1/cartoes/{id}/mover` | `{ coluna, antesDeCartaoId?, depoisDeCartaoId? }` | `204` · `400` · `404` |
| `DELETE /api/v1/cartoes/{id}` | — | `204` · `404` |
| `GET /api/v1/tags` | — | `200 Tag[]` (com `quantidadeDeCartoes`) |
| `POST /api/v1/tags` | `{ nome, cor }` | `201` com o id · `400` · `409` nome repetido ou cota |
| `PUT /api/v1/tags/{id}` | `{ nome, cor }` (os dois sempre) | `204` · `400` · `404` · `409` |
| `DELETE /api/v1/tags/{id}` | — | `204` (a tag sai de todos os cartões) · `404` |

**Depois de criar**, a API devolve só o id: invalide (ou atualize otimisticamente) as queries `quadro` e `tags`. Depois de cadastrar, vá para `/confirme-seu-email` (não há sessão até confirmar e entrar).

**Links do e-mail:** a API monta os links com a URL pública configurada (`/confirmar-email#conta=…&token=…` e `/redefinir-senha#conta=…&token=…`). Os dados vêm depois do `#` para não chegarem a nenhum servidor nem log. O front envia `conta` e `token` exatamente como vieram (o token já vem codificado para URL; não decodifique nem altere). A página `index.html` deve ter `<meta name="referrer" content="no-referrer">` como segunda proteção contra vazamento pelo header `Referer`.

**Corpo do `202`:** `{ "mensagem": "..." }`. O front usa os próprios textos (seção 4.12) e não precisa dele.

**Filtro:** busque o quadro inteiro e filtre no front (regra OU), porque os contadores "n de total" precisam do total. O `?tagIds=` da API fica disponível, mas não é necessário.

**Erros:** sempre `application/problem+json` (ProblemDetails), com `title` e `detail` em português.

| Status | Quando | O que o front faz |
|---|---|---|
| `400` | validação | `errors` é um objeto **por campo** (`{ "titulo": ["..."] }`): mostre embaixo de cada campo, com `aria-invalid`. Link recusado não traz `errors`: mostre o `detail` |
| `401` | sem sessão ou sessão expirada | limpe o cache e vá para `/entrar` (com `?voltar=`, seção 7) |
| `403` | conta sem acesso | toast genérico |
| `404` | registro não existe (inclusive de outra conta) | toast e invalide as queries |
| `409` | regra de negócio, duplicado, cota ou alteração simultânea | mostre o `detail` |
| `413` | corpo acima de 64 KB | não deve acontecer com os limites acima |
| `429` | rate limit (rotas de acesso e trocar senha) ou fila de alterações da conta | leia `Retry-After` (segundos) |
| `503` | servidor ocupado | toast "Servidor ocupado. Tente de novo em instantes." |

**Fila de alterações da conta:** a API processa **uma alteração por conta de cada vez** (até 20 esperando). Por isso, todas as mutations (cartões e tags) usam o **mesmo escopo** do TanStack Query (`scope: { id: 'alteracoes' }`), para irem em série. Em `429` com `Retry-After`, tente de novo uma vez depois do tempo indicado; se falhar de novo, desfaça e mostre o toast.

**Segurança no front:**
- Nunca guarde token, cookie ou dados da conta em `localStorage`/`sessionStorage`.
- Nunca use `dangerouslySetInnerHTML` com título, descrição ou nome de tag.
- Nenhum segredo no bundle: tudo que começa com `VITE_` é público.

## 10. Ordem de implementação

Esta ordem detalha as fases F1 e F2 do plano. **Pare ao fim de cada etapa** para validar contra o `Nerdojo.html`, nos dois temas, e rode o agente `security-reviewer` ao fim de cada fase:

1. Setup: Vite, Tailwind, shadcn, fontes, tokens (seção 3), tema claro/escuro/sistema, favicon e manifest, ESLint sem comentários, proxy `/api`.
2. Camada `api/`: cliente com `credentials`, ProblemDetails, `401` → `/entrar`, escopo único de mutations, `Retry-After`.
3. Componentes base: `NerdojoMark`, `TagChip`, `Kbd`, `LinhaDeProgresso`.
4. Entrar e Criar conta contra a API real, com o painel direito completo (prévia + headline riscada), e as telas da seção 4.12 no mesmo layout. Em desenvolvimento, os e-mails chegam no Mailpit (http://localhost:8025).
5. Quadro com dados reais: topo, progresso, colunas, cartões, "+ Novo cartão" e compositor, rodapé.
6. Filtro: Popover + Command e chips selecionados (filtro no front, regra OU, URL).
7. Painel do cartão (Sheet), seletor de tags com criação e cor, exclusão com AlertDialog.
8. Gerenciar tags + exclusão de tag.
9. Arrastar e soltar (mouse, toque e teclado) com anúncios e a rota de mover.
10. Estados: vazio, coluna vazia, sem resultado, carregando e toasts de erro.
11. Mobile: abas + swipe, FAB, Drawer.
12. Revisão de acessibilidade e o checklist da seção 11.

## 11. Checklist de aceite (tudo precisa estar ✓)

- [ ] Os únicos elementos coloridos na tela são as tags e o vermelho de erro ou destrutivo.
- [ ] O tema escuro usa `#0A0A0A` / `#141414` (preto de verdade), e "Sistema" segue o sistema operacional e é o padrão.
- [ ] O logo aparece **uma vez** por tela, no canto superior esquerdo, e o favicon é o do pacote.
- [ ] O risco de "Quero aprender" e "Estudando" corta as minúsculas ao meio (não parece sublinhado).
- [ ] O topo do quadro mostra só "Filtrar" + as tags selecionadas + "Limpar", nunca a lista de todas as tags.
- [ ] O filtro funciona com 20+ tags (busca, rolagem, selecionadas primeiro) e com a regra OU.
- [ ] Os contadores ficam em Geist Mono, e com filtro mostram "n de total".
- [ ] "+ Novo cartão" aparece no fim de cada coluna e abre a criação com aquela coluna; "Só o título" abre o compositor, com Enter (cria), Esc (fecha) e "Mais detalhes".
- [ ] Na criação, nada é salvo até "Criar cartão", e fechar com algo preenchido pergunta "Descartar cartão?".
- [ ] Focar o campo de tags mostra todas as tags, as mais usadas primeiro, e aplicar não fecha a lista.
- [ ] "Sair" pede confirmação.
- [ ] O topo fica preso ao rolar, e a borda e o desfoque só aparecem depois de rolar.
- [ ] Abrir um cartão muda a URL, voltar fecha o painel, e um link de cartão inexistente avisa "Cartão não encontrado.".
- [ ] `?voltar=` só aceita endereço do quadro.
- [ ] O arrasto mostra o cartão girado 2°, a coluna de destino destacada, a linha de 2 px e o espaço vazio, e não cobre o texto de outros cartões.
- [ ] O arrasto por teclado funciona e é anunciado em pt-BR.
- [ ] Erro ao mover: o cartão volta e aparece o toast "Não foi possível mover o cartão. Tente de novo."
- [ ] O painel do cartão tem título inline (100), coluna, tags com "Criar tag" e as 8 cores, descrição (2000) e "Excluir cartão".
- [ ] A exclusão de tag diz "A tag X será removida de N cartões." com o plural certo.
- [ ] Todos os estados vazios, o carregando e o "sem resultado" estão implementados como especificado.
- [ ] No mobile há abas com contadores, swipe, FAB e o painel de baixo para cima, com áreas de toque de 44 px ou mais. Filtro, menu da conta e criação também abrem de baixo para cima e fecham ao arrastar.
- [ ] Contraste AA, foco visível com 2 px, `aria-label` nos botões de ícone e `prefers-reduced-motion` respeitado.
- [ ] O erro de login é sempre "E-mail ou senha inválidos." (inclusive para conta não confirmada), com o atalho "Reenviar link".
- [ ] Cadastro, reenviar confirmação e esqueci a senha mostram sempre a mesma mensagem, exista o e-mail ou não.
- [ ] Abrir o link de confirmação não chama a API sozinho: a pessoa digita a senha da conta e confirma.
- [ ] `conta` e `token` são lidos do `#` e somem da barra de endereço ao abrir os links do e-mail, e há `<meta name="referrer" content="no-referrer">`.
- [ ] Trocar senha mantém a sessão atual; redefinir senha leva para Entrar; depois de troca em outro aparelho, o `401` leva para Entrar com o aviso de sessão encerrada.
- [ ] Todo texto visível está em português do Brasil, exatamente como neste documento.
- [ ] Todas as chamadas usam `/api/v1/...` com os nomes de campo da seção 9; nenhum mock, nenhum dado de domínio no `localStorage`.
- [ ] Mutations em série (escopo único); `429` respeita `Retry-After`; `401` leva para `/entrar`.
- [ ] Erros `400` aparecem embaixo do campo certo; `409` mostra o `detail` da API.
- [ ] Nenhum comentário no código; `npm run lint` e `npm run build` verdes.
