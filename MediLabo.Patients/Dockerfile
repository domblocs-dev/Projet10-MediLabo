# Étape 1 : compiler avec le SDK, qui ne sera pas dans l'image finale
FROM mcr.microsoft.com/dotnet/sdk:10.0.405 AS build
WORKDIR /src
# Les deux csproj d'abord, rangés comme sur le disque : Patients cite ..\MediLabo.Authentification
COPY MediLabo.Patients/MediLabo.Patients.csproj MediLabo.Patients/
COPY MediLabo.Authentification/MediLabo.Authentification.csproj MediLabo.Authentification/
RUN dotnet restore MediLabo.Patients/MediLabo.Patients.csproj
COPY MediLabo.Patients/ MediLabo.Patients/
COPY MediLabo.Authentification/ MediLabo.Authentification/
RUN dotnet publish MediLabo.Patients/MediLabo.Patients.csproj -c Release -o /app

# Étape 2 : l'image finale, avec le seul runtime ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:10.0.16
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "MediLabo.Patients.dll"]
