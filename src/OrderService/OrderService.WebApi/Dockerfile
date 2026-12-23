FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["OrderService.WebApi/OrderService.WebApi.csproj", "OrderService.WebApi/"]
COPY ["OrderService.DataAccess.Postgres/OrderService.DataAccess.Postgres.csproj", "OrderService.DataAccess.Postgres/"]
RUN dotnet restore "OrderService.WebApi/OrderService.WebApi.csproj"
COPY . .
WORKDIR "/src/OrderService.WebApi"
RUN dotnet publish "OrderService.WebApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrderService.WebApi.dll"]
