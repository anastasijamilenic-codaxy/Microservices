# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8082
ENV ASPNETCORE_HTTP_PORTS=8082
EXPOSE 8083


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Devices.csproj", "."]
RUN dotnet restore "./Devices.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "./Devices.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Devices.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

COPY Schemas /app/Schemas

ENV Conductor__BaseUrl=http://conductor-server:8080
ENV Conductor__AlternateUrl=http://conductor-server:8080
ENV Conductor__SleepInterval=500
ENV Conductor__MaxConcurrentWorkers=10
ENV Conductor__LongPollInterval=100

RUN ls -la

ENTRYPOINT ["dotnet", "Devices.dll"]