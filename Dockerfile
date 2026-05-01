# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# csproj dosyalarını önce kopyala (layer cache için)
COPY Entities/Entities.csproj Entities/
COPY Core/Core.csproj Core/
COPY DataAccess/DataAccess.csproj DataAccess/
COPY Business/Business.csproj Business/
COPY Presentation/Presentation.csproj Presentation/

RUN dotnet restore Presentation/Presentation.csproj

# Geri kalan kaynak kodu kopyala
COPY Entities/ Entities/
COPY Core/ Core/
COPY DataAccess/ DataAccess/
COPY Business/ Business/
COPY Presentation/ Presentation/

WORKDIR /src/Presentation
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "Presentation.dll"]
