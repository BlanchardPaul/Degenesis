# ===== Build =====
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore Degenesis.UI.Blazor/Degenesis.UI.Blazor.csproj
RUN dotnet publish Degenesis.UI.Blazor/Degenesis.UI.Blazor.csproj -c Release -o /app/publish --no-restore

# ===== Runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Degenesis.UI.Blazor.dll"]