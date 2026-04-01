# ── Build Angular ─────────────────────────────────
FROM node:22-alpine AS angular-build
WORKDIR /src
COPY client/package*.json ./
RUN npm ci
COPY client/ .
RUN npx ng build --configuration production

# ── Build .NET ───────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dotnet-build
WORKDIR /src
COPY server/PrintTracker.Api/PrintTracker.Api.csproj ./server/PrintTracker.Api/
RUN dotnet restore server/PrintTracker.Api/PrintTracker.Api.csproj
COPY server/ ./server/
RUN dotnet publish server/PrintTracker.Api/PrintTracker.Api.csproj -c Release -o /app/publish

# ── Runtime ──────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=dotnet-build /app/publish .
COPY --from=angular-build /src/dist/client/browser ./wwwroot
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "PrintTracker.Api.dll"]
