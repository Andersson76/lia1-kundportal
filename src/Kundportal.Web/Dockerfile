# Stage 1 - Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project files
COPY ["src/Kundportal.Web/Kundportal.Web.csproj", "src/Kundportal.Web/"]
COPY ["src/Kundportal.Core/Kundportal.Core.csproj", "src/Kundportal.Core/"]
COPY ["src/Kundportal.Http/Kundportal.Http.csproj", "src/Kundportal.Http/"]
COPY ["src/Kundportal.Infrastructure/Kundportal.Infrastructure.csproj", "src/Kundportal.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/Kundportal.Web/Kundportal.Web.csproj"

# Copy source code
COPY . .

# Publish application
RUN dotnet publish "src/Kundportal.Web/Kundportal.Web.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# Stage 2 - Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Run as non-root user
USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "Kundportal.Web.dll"]
