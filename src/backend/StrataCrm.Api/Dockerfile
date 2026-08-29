FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

COPY ["src/backend/Directory.Build.props", "src/backend/"]
COPY ["src/backend/StrataCrm.Api/StrataCrm.Api.csproj", "src/backend/StrataCrm.Api/"]
COPY ["src/backend/StrataCrm.Application/StrataCrm.Application.csproj", "src/backend/StrataCrm.Application/"]
COPY ["src/backend/StrataCrm.Contracts/StrataCrm.Contracts.csproj", "src/backend/StrataCrm.Contracts/"]
COPY ["src/backend/StrataCrm.Domain/StrataCrm.Domain.csproj", "src/backend/StrataCrm.Domain/"]
COPY ["src/backend/StrataCrm.Infrastructure/StrataCrm.Infrastructure.csproj", "src/backend/StrataCrm.Infrastructure/"]
RUN dotnet restore "src/backend/StrataCrm.Api/StrataCrm.Api.csproj"

COPY ["src/backend", "src/backend"]
RUN dotnet publish "src/backend/StrataCrm.Api/StrataCrm.Api.csproj" --configuration Release --no-restore --output /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
USER $APP_UID
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StrataCrm.Api.dll"]
