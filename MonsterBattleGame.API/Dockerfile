
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy the complete solution to access project references.
COPY . .

# Restore NuGet packages.
RUN dotnet restore "MonsterBattleGame.API/MonsterBattleGame.API.csproj"

# Build and publish the API.
RUN dotnet publish "MonsterBattleGame.API/MonsterBattleGame.API.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Copy published application.
COPY --from=build /app/publish .

# Configure the API to listen on HTTP port 8080.
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

# Run as a non-root user.
USER $APP_UID

ENTRYPOINT ["dotnet", "MonsterBattleGame.API.dll"]
