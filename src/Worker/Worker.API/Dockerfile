FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["Worker.API/Worker.API.csproj", "Worker.API/"]
COPY ["Worker.Infrastructure/Worker.Infrastructure.csproj", "Worker.Infrastructure/"]
COPY ["Worker.Application/Worker.Application.csproj", "Worker.Application/"]
COPY ["Worker.Domain/Worker.Domain.csproj", "Worker.Domain/"]
RUN dotnet restore "Worker.API/Worker.API.csproj"
COPY . .
WORKDIR "/src/Worker.API"
RUN dotnet build "Worker.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Worker.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Worker.API.dll"]
