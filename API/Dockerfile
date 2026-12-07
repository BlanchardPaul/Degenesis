# ===== Build =====
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Contexte de build = racine de la solution (voir docker-compose.yml)
COPY . .

RUN dotnet restore API/API.csproj
RUN dotnet publish API/API.csproj -c Release -o /app/publish --no-restore

# ===== Runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "API.dll"]