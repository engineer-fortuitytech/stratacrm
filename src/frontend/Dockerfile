FROM node:24-alpine AS build
WORKDIR /workspace/src/frontend

COPY src/frontend/package.json src/frontend/package-lock.json ./
RUN npm ci
COPY src/frontend/ ./
RUN npm run build

FROM nginx:1.29-alpine
ENV API_UPSTREAM=http://api:8080
COPY src/frontend/nginx/default.conf.template /etc/nginx/templates/default.conf.template
COPY --from=build /workspace/src/frontend/dist/strata-crm-ui/browser /usr/share/nginx/html
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=3s --start-period=10s --retries=3 \
  CMD wget -q -O /dev/null http://127.0.0.1:8080/ || exit 1
