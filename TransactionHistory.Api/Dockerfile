FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["TransactionHistory.Api/TransactionHistory.Api.csproj", "TransactionHistory.Api/"]
COPY ["TransactionHistory.Application/TransactionHistory.Application.csproj", "TransactionHistory.Application/"]
COPY ["TransactionHistory.Infrastructure/TransactionHistory.Infrastructure.csproj", "TransactionHistory.Infrastructure/"]
COPY ["TransactionHistory.Domain/TransactionHistory.Domain.csproj", "TransactionHistory.Domain/"]
RUN dotnet restore "TransactionHistory.Api/TransactionHistory.Api.csproj"
COPY . .
WORKDIR "/src/TransactionHistory.Api"
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TransactionHistory.Api.dll"]