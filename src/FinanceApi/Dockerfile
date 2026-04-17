FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/FinanceApi/FinanceApi.csproj src/FinanceApi/
COPY src/Data/Data.csproj src/Data/

RUN dotnet restore src/FinanceApi/FinanceApi.csproj 

COPY src/FinanceApi/ src/FinanceApi/
COPY src/Data/ src/Data/

RUN dotnet publish src/FinanceApi/FinanceApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "FinanceApi.dll"]