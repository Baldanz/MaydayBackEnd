# Acesse https://aka.ms/customizecontainer para saber como personalizar seu contêiner de depuração e como o Visual Studio usa este Dockerfile para criar suas imagens para uma depuração mais rápida.

# Esta fase é usada durante a execução no VS no modo rápido (Padrão para a configuração de Depuração)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

# Instala dependências necessárias para uso de LDAP
RUN apt-get update && apt-get install -y \
    libldap-2.5-0 \
    libssl3 \
    && rm -rf /var/lib/apt/lists/*

USER $APP_UID
WORKDIR /app
EXPOSE 8080


# Esta fase é usada para compilar o projeto de serviço
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Arckdan.Mayday.Api/Arckdan.Mayday.Api.csproj", "Arckdan.Mayday.Api/"]
COPY ["Arckdan.Mayday.Application/Arckdan.Mayday.Application.csproj", "Arckdan.Mayday.Application/"]
COPY ["Arckdan.Mayday.Common/Arckdan.Mayday.Common.csproj", "Arckdan.Mayday.Common/"]
COPY ["Arckdan.Mayday.Domain/Arckdan.Mayday.Domain.csproj", "Arckdan.Mayday.Domain/"]
COPY ["Arckdan.Mayday.PostgreSql.Repository/Arckdan.Mayday.PostgreSql.Repository.csproj", "Arckdan.Mayday.PostgreSql.Repository/"]
COPY ["Arckdan.Mayday.Services/Arckdan.Mayday.Services.csproj", "Arckdan.Mayday.Services/"]
COPY ["Arckdan.Mayday.IoC/Arckdan.Mayday.IoC.csproj", "Arckdan.Mayday.IoC/"]
COPY ["Arckdan.Mayday.Messaging/Arckdan.Mayday.Messaging.csproj", "Arckdan.Mayday.Messaging/"]
COPY ["Arckdan.Mayday.MySqlRepository/Arckdan.Mayday.MySql.Repository.csproj", "Arckdan.Mayday.MySqlRepository/"]
RUN dotnet restore "./Arckdan.Mayday.Api/Arckdan.Mayday.Api.csproj"
COPY . .
WORKDIR "/src/Arckdan.Mayday.Api"
RUN dotnet build "./Arckdan.Mayday.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Esta fase é usada para publicar o projeto de serviço a ser copiado para a fase final
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Arckdan.Mayday.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Esta fase é usada na produção ou quando executada no VS no modo normal (padrão quando não está usando a configuração de Depuração)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Arckdan.Mayday.Api.dll"]