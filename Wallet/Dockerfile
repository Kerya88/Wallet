FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY . .
RUN dotnet restore "Wallet/Wallet.csproj"
WORKDIR "/src/Wallet"
RUN dotnet build "Wallet.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG ASPNETCORE_ENVIRONMENT=Production
ARG BUILD_CONFIGURATION=$BUILD_CONFIGURATION
RUN dotnet publish "Wallet.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:EnvironmentName=$ASPNETCORE_ENVIRONMENT /p:UseAppHost=false

FROM base AS final
WORKDIR /app
RUN mkdir -p /app/data
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__Default="Data Source=/app/data/Wallet.db"
COPY --from=publish /app/publish .
VOLUME ["/app/data"]
ENTRYPOINT ["dotnet", "Wallet.dll"]
