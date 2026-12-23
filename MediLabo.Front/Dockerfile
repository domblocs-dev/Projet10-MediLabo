# Étape 1 : compiler avec le SDK, qui ne sera pas dans l'image finale
FROM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
WORKDIR /src
# Le csproj seul d'abord : la restauration reste en cache tant qu'il ne change pas
COPY MediLabo.Front/MediLabo.Front.csproj MediLabo.Front/
RUN dotnet restore MediLabo.Front/MediLabo.Front.csproj
COPY MediLabo.Front/ MediLabo.Front/
# Sans --no-restore : le paquet qui fournit blazor.web.js n'est ajouté
# que si le SDK voit des pages .razor, encore absentes au premier restore
RUN dotnet publish MediLabo.Front/MediLabo.Front.csproj -c Release -o /app

# Étape 2 : l'image finale, avec le seul runtime ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:10.0.16
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "MediLabo.Front.dll"]
