import { z } from 'zod';

const NOME_FORA_DO_TAMANHO = 'O nome deve ter entre 2 e 80 caracteres.';
const EMAIL_INVALIDO = 'Informe um e-mail válido.';
const SENHA_FORA_DO_TAMANHO = 'A senha deve ter entre 8 e 128 caracteres.';
const SENHAS_DIFERENTES = 'As senhas não conferem.';
const SENHA_REPETIDA = 'A nova senha deve ser diferente da atual.';

const UM_ENDERECO_SO = /^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*$/;

const nome = z.string().trim().min(2, NOME_FORA_DO_TAMANHO).max(80, NOME_FORA_DO_TAMANHO);
const email = z.string().trim().toLowerCase().max(254, EMAIL_INVALIDO).regex(UM_ENDERECO_SO, EMAIL_INVALIDO);
const senhaInformada = z.string().min(1, 'Informe a senha.').max(128, SENHA_FORA_DO_TAMANHO);
const senhaNova = z.string().min(8, SENHA_FORA_DO_TAMANHO).max(128, SENHA_FORA_DO_TAMANHO);

export const cadastroSchema = z.object({ nome, email, senha: senhaNova });

export const entradaSchema = z.object({ email, senha: senhaInformada });

export const emailSchema = z.object({ email });

export const senhaDaContaSchema = z.object({ senha: senhaInformada });

export const redefinicaoSchema = z
  .object({ novaSenha: senhaNova, confirmacao: z.string() })
  .refine(({ novaSenha, confirmacao }) => novaSenha === confirmacao, {
    path: ['confirmacao'],
    error: SENHAS_DIFERENTES,
  });

export const trocaDeSenhaSchema = z
  .object({ senhaAtual: senhaInformada, novaSenha: senhaNova, confirmacao: z.string() })
  .refine(({ senhaAtual, novaSenha }) => senhaAtual !== novaSenha, { path: ['novaSenha'], error: SENHA_REPETIDA })
  .refine(({ novaSenha, confirmacao }) => novaSenha === confirmacao, {
    path: ['confirmacao'],
    error: SENHAS_DIFERENTES,
  });
