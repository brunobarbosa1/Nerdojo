import { execFileSync } from 'node:child_process';
import { randomBytes } from 'node:crypto';
import path from 'node:path';
import { setTimeout as esperar } from 'node:timers/promises';
import { type APIRequestContext, type APIResponse, request } from 'playwright';

const API = 'http://localhost:5080/api/v1/';
const MAILPIT = 'http://localhost:8025/api/v1/';
const RAIZ_DO_MONOREPO = path.resolve(import.meta.dirname, '../../..');
const TENTATIVAS_DE_LER_O_EMAIL = 40;

const APAGAR_CONTA = `
  begin;
  delete from quadro.cartoes where tenant_id in (select id from contas.contas where email = :'email');
  delete from quadro.tags where tenant_id in (select id from contas.contas where email = :'email');
  delete from contas.credenciais where id in (select id from contas.contas where email = :'email');
  delete from contas.contas where email = :'email' returning 'apagada';
  commit;
`;

const PSQL =
  'psql --quiet --tuples-only --no-align --set ON_ERROR_STOP=1 --set email="$1" --username "$POSTGRES_USER" "$POSTGRES_DB"';

interface Busca {
  messages: { ID: string }[];
}

interface Mensagem {
  Text: string;
}

interface Pedido {
  data?: unknown;
  params?: Record<string, string>;
}

export async function pedir(api: APIRequestContext, metodo: string, rota: string, pedido: Pedido = {}) {
  let resposta: APIResponse;
  try {
    resposta = await api.fetch(rota, { method: metodo, ...pedido });
  } catch {
    throw new Error(`${metodo} ${rota} ficou sem resposta. O docker compose de desenvolvimento está rodando?`);
  }
  if (!resposta.ok()) {
    throw new Error(`${metodo} ${rota} respondeu ${resposta.status()}: ${await resposta.text()}`);
  }
  return resposta;
}

async function mensagensPara(caixa: APIRequestContext, email: string) {
  const resposta = await pedir(caixa, 'GET', 'search', { params: { query: `to:"${email}"` } });
  return ((await resposta.json()) as Busca).messages.map(({ ID }) => ID);
}

async function lerLinkDeConfirmacao(caixa: APIRequestContext, email: string) {
  for (let tentativa = 0; tentativa < TENTATIVAS_DE_LER_O_EMAIL; tentativa++) {
    const [id] = await mensagensPara(caixa, email);
    if (id) {
      const { Text } = (await (await pedir(caixa, 'GET', `message/${id}`)).json()) as Mensagem;
      const [, conta, token] = /#conta=(\S+)&token=(\S+)/.exec(Text) ?? [];
      if (conta && token) {
        return { conta, token };
      }
    }
    await esperar(250);
  }
  throw new Error('O e-mail de confirmação não chegou ao Mailpit.');
}

function apagarConta(email: string) {
  const saida = execFileSync('docker', ['compose', 'exec', '-T', 'database', 'sh', '-c', PSQL, 'sh', email], {
    cwd: RAIZ_DO_MONOREPO,
    input: APAGAR_CONTA,
    encoding: 'utf8',
    stdio: ['pipe', 'pipe', 'inherit'],
  });
  return saida.trim() === 'apagada';
}

export class ContaDeDemonstracao {
  readonly api: APIRequestContext;
  readonly #caixa: APIRequestContext;
  readonly #email = `demonstracao-${randomBytes(6).toString('hex')}@exemplo.test`;
  #cadastrada = false;

  private constructor(api: APIRequestContext, caixa: APIRequestContext) {
    this.api = api;
    this.#caixa = caixa;
  }

  static async preparar() {
    const caixa = await request.newContext({ baseURL: MAILPIT });
    await pedir(caixa, 'GET', 'info');
    return new ContaDeDemonstracao(await request.newContext({ baseURL: API }), caixa);
  }

  async abrir() {
    const email = this.#email;
    const senha = randomBytes(24).toString('base64url');
    await pedir(this.api, 'POST', 'contas/cadastro', { data: { nome: 'Ana Moraes', email, senha } });
    this.#cadastrada = true;
    const link = await lerLinkDeConfirmacao(this.#caixa, email);
    await pedir(this.api, 'POST', 'contas/confirmar-email', { data: { ...link, senha } });
    await pedir(this.api, 'POST', 'contas/login', { data: { email, senha } });
  }

  async descartar() {
    if (!apagarConta(this.#email) && this.#cadastrada) {
      throw new Error(`A conta ${this.#email} não foi encontrada no banco para ser apagada.`);
    }
    const IDs = await mensagensPara(this.#caixa, this.#email);
    if (IDs.length > 0) {
      await pedir(this.#caixa, 'DELETE', 'messages', { data: { IDs } });
    }
  }
}
