# Étape 1 : compiler avec le SDK, qui ne sera pas dans l'image finale
FROM mcr.microsoft.com/dotnet/sdk:11.0.101 AS build
WORKDIR /src
# Les deux csproj d'abord, rangés comme sur le disque : Risque cite ..\MediLabo.Authentification
COPY MediLabo.Risque/MediLabo.Risque.csproj MediLabo.Risque/
COPY MediLabo.Authentification/MediLabo.Authentification.csproj MediLabo.Authentification/
RUN dotnet restore MediLabo.Risque/MediLabo.Risque.csproj
COPY MediLabo.Risque/ MediLabo.Risque/
COPY MediLabo.Authentification/ MediLabo.Authentification/
RUN dotnet publish MediLabo.Risque/MediLabo.Risque.csproj -c Release -o /app

# Étape 2 : l'image finale, avec le seul runtime ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:11.0.1
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "MediLabo.Risque.dll"]
