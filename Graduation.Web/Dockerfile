FROM node:20-alpine AS build
WORKDIR /src

COPY Graduation.Web/package.json Graduation.Web/package-lock.json* ./
RUN npm install

COPY Graduation.Web/ ./
RUN npm run build

FROM nginx:alpine AS runtime
COPY Graduation.Web/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist /usr/share/nginx/html
EXPOSE 80
