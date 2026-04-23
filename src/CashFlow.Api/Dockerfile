FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/CashFlow.Api/CashFlow.Api.csproj                           CashFlow.Api/
COPY src/CashFlow.Application/CashFlow.Application.csproj           CashFlow.Application/
COPY src/CashFlow.Domain/CashFlow.Domain.csproj                     CashFlow.Domain/
COPY src/CashFlow.Infrastructure/CashFlow.Infrastructure.csproj     CashFlow.Infrastructure/
COPY src/CashFlow.Infrastructure.Data/CashFlow.Infrastructure.Data.csproj CashFlow.Infrastructure.Data/

RUN dotnet restore CashFlow.Api/CashFlow.Api.csproj

COPY src/CashFlow.Api/                     CashFlow.Api/
COPY src/CashFlow.Application/             CashFlow.Application/
COPY src/CashFlow.Domain/                  CashFlow.Domain/
COPY src/CashFlow.Infrastructure/          CashFlow.Infrastructure/
COPY src/CashFlow.Infrastructure.Data/     CashFlow.Infrastructure.Data/

RUN dotnet publish CashFlow.Api/CashFlow.Api.csproj \
    -c Release \
    -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CashFlow.Api.dll"]
