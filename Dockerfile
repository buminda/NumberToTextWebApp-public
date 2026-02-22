# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution + csproj first (better docker layer caching)
COPY NumberToTextWebApp.sln ./
COPY src/NumberToTextWebApp/NumberToTextWebApp.csproj src/NumberToTextWebApp/
COPY test/NumberToTextWebApp.Tests/NumberToTextWebApp.Tests.csproj test/NumberToTextWebApp.Tests/

# Restore dependencies
RUN dotnet restore

# Copy the rest of the source
COPY . ./

# Publish the web app
RUN dotnet publish src/NumberToTextWebApp/NumberToTextWebApp.csproj \
    -c Release -o /app/publish --no-restore

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Container-friendly port
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./

ENTRYPOINT ["dotnet", "NumberToTextWebApp.dll"]