import { alterar, buscar } from './cliente';

export interface Conta {
  id: string;
  nome: string;
  email: string;
}

export interface Cadastro {
  nome: string;
  email: string;
  senha: string;
}

export interface Credenciais {
  email: string;
  senha: string;
}

export interface ConfirmacaoDeEmail {
  conta: string;
  token: string;
  senha: string;
}

export interface RedefinicaoDeSenha {
  conta: string;
  token: string;
  novaSenha: string;
}

export interface TrocaDeSenha {
  senhaAtual: string;
  novaSenha: string;
}

export const obterContaAtual = () => buscar<Conta>('/contas/atual');

export const cadastrar = (cadastro: Cadastro) => alterar('POST', '/contas/cadastro', cadastro);

export const entrar = (credenciais: Credenciais) => alterar('POST', '/contas/login', credenciais);

export const sair = () => alterar('POST', '/contas/logout');

export const reenviarConfirmacao = (email: string) => alterar('POST', '/contas/reenviar-confirmacao', { email });

export const confirmarEmail = (confirmacao: ConfirmacaoDeEmail) =>
  alterar('POST', '/contas/confirmar-email', confirmacao);

export const pedirNovaSenha = (email: string) => alterar('POST', '/contas/esqueci-a-senha', { email });

export const redefinirSenha = (redefinicao: RedefinicaoDeSenha) =>
  alterar('POST', '/contas/redefinir-senha', redefinicao);

export const trocarSenha = (troca: TrocaDeSenha) => alterar('POST', '/contas/trocar-senha', troca);
