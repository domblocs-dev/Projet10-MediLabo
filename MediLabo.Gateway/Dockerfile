# Étape 1 : compiler avec le SDK, qui ne sera pas dans l'image finale
FROM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
WORKDIR /src
# Le csproj seul d'abord : la restauration reste en cache tant qu'il ne change pas
COPY MediLabo.Gateway/MediLabo.Gateway.csproj MediLabo.Gateway/
RUN dotnet restore MediLabo.Gateway/MediLabo.Gateway.csproj
COPY MediLabo.Gateway/ MediLabo.Gateway/
RUN dotnet publish MediLabo.Gateway/MediLabo.Gateway.csproj -c Release -o /app

# Étape 2 : l'image finale, avec le seul runtime ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:10.0.16
WORKDIR /app
COPY --from=build /app .
# Remplace l'ocelot.json publié (routes de Visual Studio) : doit suivre le COPY --from
COPY MediLabo.Gateway/ocelot.docker.json ocelot.json
USER $APP_UID
ENTRYPOINT ["dotnet", "MediLabo.Gateway.dll"]
