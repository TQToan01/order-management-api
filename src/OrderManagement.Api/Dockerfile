# ---------- Stage 1: Build the application ----------

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release

WORKDIR /src

COPY Directory.Build.props ./
COPY Directory.Packages.props ./
COPY global.json ./
COPY .editorconfig ./

COPY src/OrderManagement.Api/OrderManagement.Api.csproj src/OrderManagement.Api/
COPY src/OrderManagement.Application/OrderManagement.Application.csproj src/OrderManagement.Application/
COPY src/OrderManagement.Domain/OrderManagement.Domain.csproj src/OrderManagement.Domain/
COPY src/OrderManagement.Infrastructure/OrderManagement.Infrastructure.csproj src/OrderManagement.Infrastructure/

RUN dotnet restore src/OrderManagement.Api/OrderManagement.Api.csproj

COPY src/ src/

RUN dotnet publish src/OrderManagement.Api/OrderManagement.Api.csproj \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# ---------- Stage 2: Build the runtime image ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=build /app/publish ./

COPY --from=build /app/publish .

ENTRYPOINT dotnet OrderManagement.Api.dll
