FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore with project files first for better Docker cache usage.
COPY ["ElevatorSimulation.Api/ElevatorSimulation.Api.csproj", "ElevatorSimulation.Api/"]
COPY ["ElevatorSimulation.Application/ElevatorSimulation.Application.csproj", "ElevatorSimulation.Application/"]
COPY ["ElevatorSimulation.Domain/ElevatorSimulation.Domain.csproj", "ElevatorSimulation.Domain/"]
RUN dotnet restore "ElevatorSimulation.Api/ElevatorSimulation.Api.csproj"

# Copy source and publish API.
COPY . .
RUN dotnet publish "ElevatorSimulation.Api/ElevatorSimulation.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render sets PORT at runtime; default to 10000 locally.
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

ENTRYPOINT ["sh", "-c", "dotnet ElevatorSimulation.Api.dll --urls http://0.0.0.0:${PORT:-10000}"]
