# NumberToTextWebApp

## Requirements
- .NET SDK 9.0

## Build & Run (Web App)
From repo root:

```bash
dotnet restore
dotnet build
dotnet run --project src/NumberToTextWebApp/NumberToTextWebApp.csproj
```

This application can also be run as a Docker container. 

### Build the Docker image
From the repository root (where the Dockerfile is located):

```bash
docker build -t number-to-text:latest .
```

### Run the container
```bash
docker run --rm -p 8080:8080 number-to-text:latest
```

### Access the application
- Web UI: https://assignment.buminda.com.au/
- Web UI: if you are running locally : http://localhost:8080  
- API endpoint: http://localhost:8080/api/number-to-text

### Notes
- The container listens on port 8080 internally.