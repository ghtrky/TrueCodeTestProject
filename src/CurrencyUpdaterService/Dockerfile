FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/CurrencyUpdaterService/CurrencyUpdaterService.csproj src/CurrencyUpdaterService/
COPY src/Data/Data.csproj src/Data/

RUN dotnet restore src/CurrencyUpdaterService/CurrencyUpdaterService.csproj 

COPY src/CurrencyUpdaterService/ src/CurrencyUpdaterService/
COPY src/Data/ src/Data/

RUN dotnet publish src/CurrencyUpdaterService/CurrencyUpdaterService.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "CurrencyUpdaterService.dll"]