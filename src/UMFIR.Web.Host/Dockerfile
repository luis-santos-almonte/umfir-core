#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["NuGet.Config", "."]
COPY ["src/UMFIR.Web.Host/UMFIR.Web.Host.csproj", "src/UMFIR.Web.Host/"]
COPY ["src/UMFIR.Web.Core/UMFIR.Web.Core.csproj", "src/UMFIR.Web.Core/"]
COPY ["src/UMFIR.Application/UMFIR.Application.csproj", "src/UMFIR.Application/"]
COPY ["src/UMFIR.Core/UMFIR.Core.csproj", "src/UMFIR.Core/"]
COPY ["src/UMFIR.EntityFrameworkCore/UMFIR.EntityFrameworkCore.csproj", "src/UMFIR.EntityFrameworkCore/"]
RUN dotnet restore "./src/UMFIR.Web.Host/./UMFIR.Web.Host.csproj"
COPY . .
WORKDIR "/src/src/UMFIR.Web.Host"
RUN dotnet build "./UMFIR.Web.Host.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./UMFIR.Web.Host.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "UMFIR.Web.Host.dll"]