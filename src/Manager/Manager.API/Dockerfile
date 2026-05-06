FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Manager.API/Manager.API.csproj", "Manager.API/"]
COPY ["Manager.Infrastructure/Manager.Infrastructure.csproj", "Manager.Infrastructure/"]
COPY ["Manager.Application/Manager.Application.csproj", "Manager.Application/"]
COPY ["Manager.Domain/Manager.Domain.csproj", "Manager.Domain/"]
RUN dotnet restore "Manager.API/Manager.API.csproj"
COPY . .
WORKDIR "/src/Manager.API"
RUN dotnet build "Manager.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Manager.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Manager.API.dll"]
