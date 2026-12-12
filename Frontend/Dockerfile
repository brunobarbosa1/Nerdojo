FROM node:24-alpine AS build
WORKDIR /source
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
ARG APP_URL_PUBLICA
RUN npm run build

FROM nginx:1.30-alpine
RUN rm /etc/nginx/conf.d/default.conf
COPY --from=build /source/dist /usr/share/nginx/html
COPY nginx/nginx.conf /etc/nginx/nginx.conf
COPY nginx/cabecalhos.conf /etc/nginx/cabecalhos.conf
COPY nginx/site.conf.template /etc/nginx/templates/site.conf.template
COPY --chmod=755 nginx/definir-dominio.envsh /docker-entrypoint.d/10-definir-dominio.envsh
EXPOSE 80 443
HEALTHCHECK --interval=10s --timeout=3s --start-period=10s --retries=5 \
    CMD ["wget", "-q", "-O", "/dev/null", "http://127.0.0.1:8081/pronto"]
