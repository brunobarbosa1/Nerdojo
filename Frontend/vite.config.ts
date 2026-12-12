import path from 'node:path';
import tailwindcss from '@tailwindcss/vite';
import react from '@vitejs/plugin-react';
import { defineConfig, type Plugin } from 'vite';

const API_LOCAL = 'http://localhost:5080';
const URL_PUBLICA = urlPublica(process.env.APP_URL_PUBLICA || 'http://localhost:5173');

function urlPublica(valor: string) {
  const { protocol, href } = new URL(valor);
  if (!['http:', 'https:'].includes(protocol)) {
    throw new Error('APP_URL_PUBLICA precisa começar com http:// ou https://');
  }
  return href.replace(/\/+$/, '');
}

const urlPublicaNoHtml: Plugin = {
  name: 'url-publica-no-html',
  transformIndexHtml: (html) => html.replaceAll('%APP_URL_PUBLICA%', () => URL_PUBLICA),
};

export default defineConfig({
  plugins: [react(), tailwindcss(), urlPublicaNoHtml],
  resolve: {
    alias: { '@': path.resolve(import.meta.dirname, 'src') },
  },
  server: {
    port: 5173,
    strictPort: true,
    proxy: { '/api': API_LOCAL },
  },
  preview: {
    proxy: { '/api': API_LOCAL },
  },
});
