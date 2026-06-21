# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["AeroStreamLogistics-UI/AeroStreamLogistics-UI.csproj", "AeroStreamLogistics-UI/"]
RUN dotnet restore "AeroStreamLogistics-UI/AeroStreamLogistics-UI.csproj"

COPY . .
RUN dotnet build "AeroStreamLogistics-UI/AeroStreamLogistics-UI.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "AeroStreamLogistics-UI/AeroStreamLogistics-UI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AeroStreamLogistics-UI.dll"]