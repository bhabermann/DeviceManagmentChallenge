FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["DeviceManagementChallenge.slnx", "./"]
COPY ["Directory.Build.props", "./"]
COPY ["src/DeviceManagementChallenge.Api/DeviceManagementChallenge.Api.csproj", "src/DeviceManagementChallenge.Api/"]
COPY ["src/DeviceManagementChallenge.Application/DeviceManagementChallenge.Application.csproj", "src/DeviceManagementChallenge.Application/"]
COPY ["src/DeviceManagementChallenge.Domain/DeviceManagementChallenge.Domain.csproj", "src/DeviceManagementChallenge.Domain/"]
COPY ["src/DeviceManagementChallenge.Infrastructure/DeviceManagementChallenge.Infrastructure.csproj", "src/DeviceManagementChallenge.Infrastructure/"]

RUN dotnet restore "src/DeviceManagementChallenge.Api/DeviceManagementChallenge.Api.csproj"

COPY . .
RUN dotnet publish "src/DeviceManagementChallenge.Api/DeviceManagementChallenge.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "DeviceManagementChallenge.Api.dll"]
