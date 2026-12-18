
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy the complete solution to access project references.
COPY . .

# Restore NuGet packages.
RUN dotnet restore "MonsterBattleGame.Blazor/MonsterBattleGame.Blazor.csproj"

# Build and publish the Blazor application.
RUN dotnet publish "MonsterBattleGame.Blazor/MonsterBattleGame.Blazor.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Copy published application.
COPY --from=build /app/publish .

# Configure the Blazor application.
ENV ASPNETCORE_URLS=http://+:8080
ENV ApiBaseUrl=http://api:8080/

EXPOSE 8080

# Run as a non-root user.
USER $APP_UID

ENTRYPOINT ["dotnet", "MonsterBattleGame.Blazor.dll"]
