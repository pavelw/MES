# Dockerfile for the independent Strava import API.
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OpenMES.StravaImport.WebApi/OpenMES.StravaImport.WebApi.csproj", "OpenMES.StravaImport.WebApi/"]
COPY ["OpenMES.StravaImport.Core/OpenMES.StravaImport.Core.csproj", "OpenMES.StravaImport.Core/"]
COPY ["OpenMES.StravaImport.Infrastructure/OpenMES.StravaImport.Infrastructure.csproj", "OpenMES.StravaImport.Infrastructure/"]
COPY ["OpenMES.ServiceDefaults/OpenMES.ServiceDefaults.csproj", "OpenMES.ServiceDefaults/"]
RUN dotnet restore "./OpenMES.StravaImport.WebApi/OpenMES.StravaImport.WebApi.csproj"
COPY . .
WORKDIR "/src/OpenMES.StravaImport.WebApi"
RUN dotnet publish "./OpenMES.StravaImport.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OpenMES.StravaImport.WebApi.dll"]
