# FileIngestionService

## Overview

`FileIngestionService` is a .NET isolated Azure Functions app packaged as a Linux container.

It contains:
- A blob-triggered function that watches `incoming/{name}` in the storage account configured by `AzureWebJobsStorage`
- An HTTP health endpoint at `/api/health`

The container is configured to:
- Listen on port `80`
- Expose a Docker health check against `http://127.0.0.1:80/api/health`

---

## Prerequisites

Before running or deploying the container, make sure you have:

- Docker Desktop installed
- An Azure Storage account connection string
- A container registry if you want to deploy remotely, for example Docker Hub or Azure Container Registry
- Optional: Azure subscription and Azure Container Apps or Azure App Service if deploying to Azure

---

## Required configuration

This app requires these environment variables:

### Required

- `AzureWebJobsStorage`
  - Azure Storage connection string
  - Used by:
	- The blob trigger
	- The blob storage health check

- `FUNCTIONS_WORKER_RUNTIME=dotnet-isolated`

### Recommended

- `ASPNETCORE_URLS=http://+:80`
- `APPLICATIONINSIGHTS_CONNECTION_STRING`
  - Recommended for production telemetry

### Platform-specific

- `WEBSITES_PORT=80`
  - Use this only when hosting the container in Azure App Service and the platform requires an explicit container port setting

> Do not use `local.settings.json` in production. Supply secrets through container environment variables or the hosting platform secret store.

---

## Network and ports

- Container port: `80`
- Health endpoint: `GET /api/health`
- Local Docker mapping example: host `8080` -> container `80`

Local URL example:
- `http://localhost:8080/api/health`

---

## Run locally with Docker Desktop

### 1. Build the image

From the repository root:

```powershell
docker build -t fileingestionservice:local -f FileIngestionService/Dockerfile .
```

### 2. Run the container

Replace `<YOUR_STORAGE_CONNECTION_STRING>` with a valid Azure Storage connection string.

```powershell
docker run --rm -p 8080:80 --name fileingestionservice \
  -e AzureWebJobsStorage="<YOUR_STORAGE_CONNECTION_STRING>" \
  -e FUNCTIONS_WORKER_RUNTIME="dotnet-isolated" \
  -e ASPNETCORE_URLS="http://+:80" \
  fileingestionservice:local
```

### 3. Verify health

Open in browser or call with curl:

```powershell
curl http://localhost:8080/api/health
```

A healthy response should return HTTP `200`.

### 4. Test blob ingestion

Upload a blob into the `incoming` container of the storage account referenced by `AzureWebJobsStorage`.

The function should process the blob automatically.

---

## Deploy to a container registry

### Docker Hub example

```powershell
docker tag fileingestionservice:local <dockerhub-user>/fileingestionservice:latest
docker push <dockerhub-user>/fileingestionservice:latest
```

### Azure Container Registry example

```powershell
docker tag fileingestionservice:local <acr-name>.azurecr.io/fileingestionservice:latest
docker push <acr-name>.azurecr.io/fileingestionservice:latest
```

---

## Deploy to Azure Container Apps

Azure Container Apps is a good fit for internet-accessible container hosting.

### Recommended settings

- Ingress: external
- Target port: `80`
- Health probe path: `/api/health`
- CPU and memory: choose based on workload
- Secrets: store `AzureWebJobsStorage` and `APPLICATIONINSIGHTS_CONNECTION_STRING` as secrets or environment variables

### Important configuration

- Container image: your pushed image
- Target port: `80`
- Health probes:
  - Startup probe: `/api/health`
  - Liveness probe: `/api/health`
  - Readiness probe: `/api/health`
- Environment variables:
  - `AzureWebJobsStorage`
  - `FUNCTIONS_WORKER_RUNTIME=dotnet-isolated`
  - `ASPNETCORE_URLS=http://+:80`
  - `APPLICATIONINSIGHTS_CONNECTION_STRING` if used

### Example Azure CLI shape

```powershell
az containerapp create \
  --name fileingestionservice \
  --resource-group <resource-group> \
  --environment <container-app-environment> \
  --image <registry>/<image>:<tag> \
  --target-port 80 \
  --ingress external \
  --env-vars FUNCTIONS_WORKER_RUNTIME=dotnet-isolated ASPNETCORE_URLS=http://+:80
```

After creation, add the secret-backed `AzureWebJobsStorage` value in the platform configuration.

---

## Deploy to Azure App Service for Containers

If you use Azure App Service with a custom container:

### Recommended settings

- Container port: `80`
- App setting `WEBSITES_PORT=80` if required by the hosting setup
- App settings:
  - `AzureWebJobsStorage`
  - `FUNCTIONS_WORKER_RUNTIME=dotnet-isolated`
  - `ASPNETCORE_URLS=http://+:80`
  - `APPLICATIONINSIGHTS_CONNECTION_STRING`

### Notes

- App Service routes traffic to the port your container listens on
- Port `80` is the safest default for this image
- Health validation can use `/api/health`

---

## Pre-run checklist

Before running locally or deploying, verify:

- Docker Desktop is running
- The image builds successfully
- `AzureWebJobsStorage` points to a valid storage account
- The storage account has or can create a blob container named `incoming`
- Port `80` is the internal container port
- Local host port `8080` is free if using the sample command
- Secrets are not committed to source control

---

## Operational recommendations

- Use a managed secret store for production secrets
- Enable Application Insights for production monitoring
- Restrict public access if only internal systems should call the health endpoint
- Use HTTPS at the hosting platform edge
- Keep the image tagged with immutable versions for release deployments

---

## Quick start

```powershell
docker build -t fileingestionservice:local -f FileIngestionService/Dockerfile .
docker run --rm -p 8080:80 --name fileingestionservice -e AzureWebJobsStorage="<YOUR_STORAGE_CONNECTION_STRING>" -e FUNCTIONS_WORKER_RUNTIME="dotnet-isolated" -e ASPNETCORE_URLS="http://+:80" fileingestionservice:local
curl http://localhost:8080/api/health
```


