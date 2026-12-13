# Nerdojo (Frontend)

Interface do Nerdojo em React, Vite e TypeScript.

```bash
docker compose up -d --build   # na raiz: banco, API e Mailpit
cd Frontend
npm ci
npm run dev                    # http://localhost:5173
```

As animações do README da raiz ficam em [`design/animacoes/`](design/animacoes). Para gravar de novo, com o `docker compose` acima rodando:

```bash
npm run gravar-demo
```

Precisa do Google Chrome e de um ffmpeg com WebP (no macOS, `brew install ffmpeg-full`). O roteiro cria uma conta de demonstração no banco local e a apaga no fim.

Os e-mails de confirmação e de senha chegam no Mailpit, em http://localhost:8025.

Convenções em [`CLAUDE.md`](CLAUDE.md), design em [`design/`](design).
