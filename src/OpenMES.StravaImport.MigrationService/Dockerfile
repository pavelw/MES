FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

COPY ["OpenMES.StravaImport.MigrationService/OpenMES.StravaImport.MigrationService.csproj", "OpenMES.StravaImport.MigrationService/"]
COPY ["OpenMES.StravaImport.Infrastructure/OpenMES.StravaImport.Infrastructure.csproj", "OpenMES.StravaImport.Infrastructure/"]
COPY ["OpenMES.StravaImport.Core/OpenMES.StravaImport.Core.csproj", "OpenMES.StravaImport.Core/"]
COPY ["OpenMES.ServiceDefaults/OpenMES.ServiceDefaults.csproj", "OpenMES.ServiceDefaults/"]
RUN dotnet restore "OpenMES.StravaImport.MigrationService/OpenMES.StravaImport.MigrationService.csproj"

COPY . .
WORKDIR "/src/OpenMES.StravaImport.MigrationService"
RUN dotnet publish "OpenMES.StravaImport.MigrationService.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0-alpine AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OpenMES.StravaImport.MigrationService.dll"]
