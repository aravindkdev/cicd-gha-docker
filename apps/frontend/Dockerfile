FROM node:24.24.0-alpine3.25 AS build
WORKDIR /app
ENV NEXT_TELEMETRY_DISABLED=1
COPY package.json pnpm-lock.yaml pnpm-workspace.yaml ./
COPY apps/frontend/package.json apps/frontend/
RUN npm install --global "pnpm@$(node -p 'require("./package.json").packageManager.split("@")[1]')" \
    && pnpm install --frozen-lockfile
COPY apps/frontend/ apps/frontend/
RUN pnpm --filter frontend build

FROM alpine:3.25.1 AS runtime
RUN apk add --no-cache ca-certificates libstdc++ \
    && addgroup -g 1000 node && adduser -D -u 1000 -G node node
WORKDIR /app
ENV NODE_ENV=production \
    NEXT_TELEMETRY_DISABLED=1 \
    HOSTNAME=0.0.0.0 \
    PORT=3000
COPY --from=build /usr/local/bin/node /usr/local/bin/node
COPY --from=build --chown=node:node /app/apps/frontend/.next/standalone ./
COPY --from=build /app/apps/frontend/public ./apps/frontend/public
COPY --from=build /app/apps/frontend/.next/static ./apps/frontend/.next/static
USER 1000:1000
EXPOSE 3000
CMD ["node", "apps/frontend/server.js"]
