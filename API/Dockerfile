# Stage de build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copiar solução e todos os projetos
COPY ["Pedidos.sln", "."]
COPY ["API/Pedidos.API.csproj", "API/"]
COPY ["Worker/Pedidos.Worker.csproj", "Worker/"]
COPY ["Application/Pedidos.Application.csproj", "Application/"]
COPY ["Domain/Pedidos.Domain.csproj", "Domain/"]
COPY ["Infrastructure/Pedidos.Infrastructure.csproj", "Infrastructure/"]

# Restaurar dependências
RUN dotnet restore "Pedidos.sln"

# Copiar todo o código-fonte
COPY . .

# Build e publish da API
WORKDIR "/src/API"
RUN dotnet publish "Pedidos.API.csproj" -c Release -o /app/publish

# Stage de runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Instalar curl para health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Pedidos.API.dll"]