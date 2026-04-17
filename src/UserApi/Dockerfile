FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/UserApi/UserApi.csproj src/UserApi/
COPY src/Data/Data.csproj src/Data/

RUN dotnet restore src/UserApi/UserApi.csproj

COPY src/UserApi/ src/UserApi/
COPY src/Data/ src/Data/

RUN dotnet publish src/UserApi/UserApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "UserApi.dll"]