# Dockerfile for the independent Strava import frontend.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OpenMES.StravaImport.WebClient/OpenMES.StravaImport.WebClient.csproj", "OpenMES.StravaImport.WebClient/"]
COPY ["OpenMES.ServiceDefaults/OpenMES.ServiceDefaults.csproj", "OpenMES.ServiceDefaults/"]
RUN dotnet restore "./OpenMES.StravaImport.WebClient/OpenMES.StravaImport.WebClient.csproj"
COPY . .
WORKDIR "/src/OpenMES.StravaImport.WebClient"
RUN dotnet publish "./OpenMES.StravaImport.WebClient.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OpenMES.StravaImport.WebClient.dll"]
