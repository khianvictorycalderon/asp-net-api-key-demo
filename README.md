# ASP NET Api Key Demo
Simulating reading API Key from request's header.

## Preview
![Apixer Preview](preview.png)

## API Endpoints
- `/api/users`        - GET, POST

## Usage
- GET method doesn't require any verification
- POST method requires a field `"ApiKey": "<your-api-key>"` which any of the keys are:
    - `Ae5`
    - `Ys3`
    - `Xt1`

## Setup
1. Clone this repository by running `git clone https://github.com/khianvictorycalderon/asp-net-api-key-demo.git`
2. Update the `appsettings.Development.json` depending on your frontend origin *(The `Cors: { "AllowedOrigins": [] }` part)*.
3. Run `dotnet watch run` to run your server with a hot reload.

---

## Prerequisites:
- DotNet