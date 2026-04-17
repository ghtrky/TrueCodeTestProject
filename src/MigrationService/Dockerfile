FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/MigrationService/MigrationService.csproj src/MigrationService/
COPY src/Data/Data.csproj src/Data/

RUN dotnet restore src/MigrationService/MigrationService.csproj 

COPY src/MigrationService/ src/MigrationService/
COPY src/Data/ src/Data/

RUN dotnet publish src/MigrationService/MigrationService.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "MigrationService.dll"]