FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/UMFIR.Web.Host/UMFIR.Web.Host.csproj", "src/UMFIR.Web.Host/"]
COPY ["src/UMFIR.Web.Core/UMFIR.Web.Core.csproj", "src/UMFIR.Web.Core/"]
COPY ["src/UMFIR.Application/UMFIR.Application.csproj", "src/UMFIR.Application/"]
COPY ["src/UMFIR.Core/UMFIR.Core.csproj", "src/UMFIR.Core/"]
COPY ["src/UMFIR.EntityFrameworkCore/UMFIR.EntityFrameworkCore.csproj", "src/UMFIR.EntityFrameworkCore/"]
WORKDIR "/src/src/UMFIR.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/UMFIR.Web.Host", "src/UMFIR.Web.Host"]
COPY ["src/UMFIR.Web.Core", "src/UMFIR.Web.Core"]
COPY ["src/UMFIR.Application", "src/UMFIR.Application"]
COPY ["src/UMFIR.Core", "src/UMFIR.Core"]
COPY ["src/UMFIR.EntityFrameworkCore", "src/UMFIR.EntityFrameworkCore"]
WORKDIR "/src/src/UMFIR.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "UMFIR.Web.Host.dll"]
