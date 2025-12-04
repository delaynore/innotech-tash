FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Innotech.Web/Innotech.Web.csproj", "Innotech.Web/"]
COPY ["Innotech.Application/Innotech.Application.csproj", "Innotech.Application/"]
COPY ["Innotech.Domain/Innotech.Domain.csproj", "Innotech.Domain/"]
COPY ["Innotech.Infrastructure/Innotech.Infrastructure.csproj", "Innotech.Infrastructure/"]
RUN dotnet restore "Innotech.Web/Innotech.Web.csproj"
COPY . .
WORKDIR "/src/Innotech.Web"
RUN dotnet build "./Innotech.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Innotech.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Innotech.Web.dll"]
