# Steg 1: bygg React-appen
FROM node:22-alpine AS web
WORKDIR /web
COPY src/Kappahl.Web/package.json src/Kappahl.Web/package-lock.json ./
RUN npm ci
COPY src/Kappahl.Web/ ./
RUN npm run build

# Steg 2: bygg och publicera API:t
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api
WORKDIR /src
COPY src/Kappahl.Api/Kappahl.Api.csproj Kappahl.Api/
RUN dotnet restore Kappahl.Api/Kappahl.Api.csproj
COPY src/Kappahl.Api/ Kappahl.Api/
RUN dotnet publish Kappahl.Api/Kappahl.Api.csproj -c Release -o /app

# Steg 3: färdig app, React-filerna läggs i wwwroot
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=api /app ./
COPY --from=web /web/dist ./wwwroot

# Databasen ligger i /tmp, som appen får skriva i
ENV ConnectionStrings__Default="Data Source=/tmp/kappahl.db"
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Kappahl.Api.dll"] 