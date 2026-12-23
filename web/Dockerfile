FROM --platform=$BUILDPLATFORM node:24-alpine AS build
WORKDIR /web
COPY package*.json ./
RUN npm ci
COPY . .
RUN npm run build

FROM node:24-alpine
WORKDIR /web
COPY --from=build /web/package.json .
COPY --from=build /web/build build
ENV BODY_SIZE_LIMIT=3M
USER node
EXPOSE 3000
CMD ["node", "build"]
