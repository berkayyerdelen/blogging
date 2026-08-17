# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore (copy csproj files first for layer caching)
COPY src/Blogging.SharedKernel/Blogging.SharedKernel.csproj src/Blogging.SharedKernel/
COPY src/Blogging.Domain/Blogging.Domain.csproj src/Blogging.Domain/
COPY src/Blogging.Application/Blogging.Application.csproj src/Blogging.Application/
COPY src/Blogging.Infrastructure/Blogging.Infrastructure.csproj src/Blogging.Infrastructure/
COPY src/Blogging.Api/Blogging.Api.csproj src/Blogging.Api/
RUN dotnet restore src/Blogging.Api/Blogging.Api.csproj

# Copy the rest and publish
COPY src/ src/
RUN dotnet publish src/Blogging.Api/Blogging.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Pin by digest in a real pipeline: mcr.microsoft.com/dotnet/aspnet:10.0@sha256:<digest>
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# curl for the container HEALTHCHECK
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Run as the image's non-root user.
USER $APP_UID

HEALTHCHECK --interval=15s --timeout=3s --start-period=20s --retries=5 \
    CMD curl -fsS http://localhost:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "Blogging.Api.dll"]
