FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["KvizAplikacija/KvizAplikacija.csproj", "KvizAplikacija/"]
RUN dotnet restore "KvizAplikacija/KvizAplikacija.csproj"
COPY . .
WORKDIR "/src/KvizAplikacija"
RUN dotnet build "./KvizAplikacija.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./KvizAplikacija.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "KvizAplikacija.dll"]
