# Ocelot Round Robin Sample

This repository contains a minimal example of Ocelot load balancing between two ASP.NET Core services without Docker.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

## Project Structure

- `src/ServiceA` - Sample downstream service A.
- `src/ServiceB` - Sample downstream service B.
- `src/Gateway` - Ocelot API Gateway with round-robin load balancing.

## How to Run

1. Restore dependencies:

   ```bash
   dotnet restore
   ```

2. Start Service A in a terminal:

   ```bash
   dotnet run --project src/ServiceA/ServiceA.csproj
   ```

3. Start Service B in another terminal:

   ```bash
   dotnet run --project src/ServiceB/ServiceB.csproj
   ```

4. Start the Gateway in a third terminal:

   ```bash
   dotnet run --project src/Gateway/Gateway.csproj
   ```

5. Call the gateway multiple times to see round-robin responses:

   ```bash
   curl http://localhost:5000/api/hello
   ```

Each call should alternate between `ServiceA` and `ServiceB` in the JSON response.

## Configuration Notes

- The Ocelot route is configured in `src/Gateway/ocelot.json`.
- The gateway listens on `http://localhost:5000`.
- Downstream services run on `http://localhost:5001` and `http://localhost:5002`.
