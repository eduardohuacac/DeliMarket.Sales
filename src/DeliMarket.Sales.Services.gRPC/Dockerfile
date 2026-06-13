FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/DeliMarket.Sales.Services.gRPC/DeliMarket.Sales.Services.gRPC.csproj", "src/DeliMarket.Sales.Services.gRPC/"]
COPY ["src/DeliMarket.Sales.Application.UseCases/DeliMarket.Sales.Application.UseCases.csproj", "src/DeliMarket.Sales.Application.UseCases/"]
COPY ["src/DeliMarket.Sales.Application.Interface/DeliMarket.Sales.Application.Interface.csproj", "src/DeliMarket.Sales.Application.Interface/"]
COPY ["src/DeliMarket.Sales.Domain/DeliMarket.Sales.Domain.csproj", "src/DeliMarket.Sales.Domain/"]
COPY ["src/DeliMarket.Sales.Persistence/DeliMarket.Sales.Persistence.csproj", "src/DeliMarket.Sales.Persistence/"]
COPY ["src/DeliMarket.Sales.Infraestructure/DeliMarket.Sales.Infraestructure.csproj", "src/DeliMarket.Sales.Infraestructure/"]
RUN dotnet restore "src/DeliMarket.Sales.Services.gRPC/DeliMarket.Sales.Services.gRPC.csproj"
COPY . .
WORKDIR "/src/src/DeliMarket.Sales.Services.gRPC"
RUN dotnet build "DeliMarket.Sales.Services.gRPC.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DeliMarket.Sales.Services.gRPC.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DeliMarket.Sales.Services.gRPC.dll"]