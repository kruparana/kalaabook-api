FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Directory.Build.props ./
COPY src/KalaaBook.Domain/KalaaBook.Domain.csproj src/KalaaBook.Domain/
COPY src/KalaaBook.Application/KalaaBook.Application.csproj src/KalaaBook.Application/
COPY src/KalaaBook.Infrastructure/KalaaBook.Infrastructure.csproj src/KalaaBook.Infrastructure/
COPY src/KalaaBook.Api/KalaaBook.Api.csproj src/KalaaBook.Api/

RUN dotnet restore src/KalaaBook.Api/KalaaBook.Api.csproj

COPY src/ src/
RUN dotnet publish src/KalaaBook.Api/KalaaBook.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir -p /app/wwwroot/uploads && chown -R app:app /app
USER app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=15s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "KalaaBook.Api.dll"]
