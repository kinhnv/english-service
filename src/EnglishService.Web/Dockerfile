# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["src/EnglishService.Web/EnglishService.Web.csproj", "src/EnglishService.Web/"]
COPY ["src/EnglishService.Infrastructure/EnglishService.Infrastructure.csproj", "src/EnglishService.Infrastructure/"]
COPY ["src/EnglishService.UseCases/EnglishService.UseCases.csproj", "src/EnglishService.UseCases/"]
COPY ["src/EnglishService.Core/EnglishService.Core.csproj", "src/EnglishService.Core/"]
COPY ["Directory.Packages.props", "Directory.Build.props", "nuget.config", "./"]
RUN dotnet restore "src/EnglishService.Web/EnglishService.Web.csproj"

COPY . .

WORKDIR "/src/src/EnglishService.Web"
RUN dotnet publish "EnglishService.Web.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:80

COPY --from=build /app/publish .

EXPOSE 80

ENTRYPOINT ["dotnet", "EnglishService.Web.dll"]
