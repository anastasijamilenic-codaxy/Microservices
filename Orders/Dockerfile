FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8083
EXPOSE 8083

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
ENV NUGET_PACKAGES=/root/.nuget/packages

COPY ["Orders.csproj", "."]
RUN dotnet restore "Orders.csproj"

COPY . .
RUN dotnet build "Orders.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Orders.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENV Conductor__BaseUrl=http://conductor-server:8080
ENV Conductor__AlternateUrl=http://conductor-server:8080
ENV Conductor__SleepInterval=500
ENV Conductor__MaxConcurrentWorkers=10
ENV Conductor__LongPollInterval=100

ENTRYPOINT ["dotnet", "Orders.dll"]
