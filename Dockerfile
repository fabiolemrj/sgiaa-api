FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/backend/SGIAA.Domain/SGIAA.Domain.csproj src/backend/SGIAA.Domain/
COPY src/backend/SGIAA.Application/SGIAA.Application.csproj src/backend/SGIAA.Application/
COPY src/backend/SGIAA.Infrastructure/SGIAA.Infrastructure.csproj src/backend/SGIAA.Infrastructure/
COPY src/backend/SGIAA.Api/SGIAA.Api.csproj src/backend/SGIAA.Api/
RUN dotnet restore src/backend/SGIAA.Api/SGIAA.Api.csproj

COPY src/backend/ src/backend/
RUN dotnet publish src/backend/SGIAA.Api/SGIAA.Api.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build --chown=app:app /app/publish .
COPY --chown=app:app deploy/docker/backend-entrypoint.sh /app/entrypoint.sh
RUN chmod 755 /app/entrypoint.sh

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER app
HEALTHCHECK --interval=30s --timeout=5s --start-period=20s --retries=3 \
    CMD curl -fsS "http://localhost:${PORT:-8080}/health" || exit 1

ENTRYPOINT ["/app/entrypoint.sh"]
