import js from '@eslint/js';
import { defineConfig, globalIgnores } from 'eslint/config';
import reactHooks from 'eslint-plugin-react-hooks';
import reactRefresh from 'eslint-plugin-react-refresh';
import globals from 'globals';
import tseslint from 'typescript-eslint';

const semComentarios = {
  meta: {
    type: 'problem',
    schema: [],
    messages: { comentario: 'Comentários são proibidos no código. Melhore o nome ou leve a decisão para um ADR.' },
  },
  create: (contexto) => ({
    Program() {
      for (const comentario of contexto.sourceCode.getAllComments()) {
        contexto.report({ loc: comentario.loc, messageId: 'comentario' });
      }
    },
  }),
};

export default defineConfig([
  globalIgnores(['dist', 'design']),
  {
    files: ['**/*.{js,ts,tsx}'],
    linterOptions: { noInlineConfig: true },
    plugins: { projeto: { rules: { 'sem-comentarios': semComentarios } } },
    rules: { 'projeto/sem-comentarios': 'error' },
  },
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      js.configs.recommended,
      tseslint.configs.strictTypeChecked,
      reactHooks.configs.flat.recommended,
      reactRefresh.configs.vite,
    ],
    languageOptions: {
      globals: globals.browser,
      parserOptions: { projectService: true, tsconfigRootDir: import.meta.dirname },
    },
    rules: {
      '@typescript-eslint/no-misused-promises': ['error', { checksVoidReturn: { attributes: false } }],
      '@typescript-eslint/restrict-template-expressions': ['error', { allowNumber: true }],
      'no-restricted-syntax': [
        'error',
        ...[
          "JSXAttribute[name.name='dangerouslySetInnerHTML']",
          "Property[key.name='dangerouslySetInnerHTML']",
          "Property[key.value='dangerouslySetInnerHTML']",
          'AssignmentExpression[left.property.name=/^(innerHTML|outerHTML)$/]',
          "CallExpression[callee.property.name='insertAdjacentHTML']",
        ].map((selector) => ({ selector, message: 'O texto vem de pessoas: deixe o React escapar.' })),
      ],
    },
  },
  {
    files: ['src/components/ui/**'],
    rules: { 'react-refresh/only-export-components': 'off' },
  },
]);
