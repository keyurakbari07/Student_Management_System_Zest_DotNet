FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/StudentManagement.Api/StudentManagement.Api.csproj", "src/StudentManagement.Api/"]
COPY ["src/StudentManagement.Core/StudentManagement.Core.csproj", "src/StudentManagement.Core/"]
COPY ["src/StudentManagement.Infrastructure/StudentManagement.Infrastructure.csproj", "src/StudentManagement.Infrastructure/"]
RUN dotnet restore "./src/StudentManagement.Api/StudentManagement.Api.csproj"
COPY . .
WORKDIR "/src/src/StudentManagement.Api"
RUN dotnet build "./StudentManagement.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./StudentManagement.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StudentManagement.Api.dll"]
